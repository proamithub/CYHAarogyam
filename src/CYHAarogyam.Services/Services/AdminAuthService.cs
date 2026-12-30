using System.Security.Cryptography;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;
using Microsoft.Data.SqlClient;

namespace CYHAarogyam.Services.Services;

/// <summary>
/// Handles admin login (with optional non-DB demo preview login), initial SuperAdmin setup, and PBKDF2 hashing.
/// </summary>
public sealed class AdminAuthService(
    IUnitOfWork unitOfWork,
    FallbackRunner fallback,
    AdminDemoSettings demoSettings) : IAdminAuthService
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public Task<bool> NeedsInitialSetupAsync() =>
        fallback.RunAsync(
            async () => await unitOfWork.Admin.CountAdminsAsync() == 0,
            () => false);

    public AdminAuthResult DemoBypassLogin()
    {
        if (!demoSettings.EnableDemoBypass)
        {
            return new AdminAuthResult(false, "Demo bypass login is disabled.");
        }

        return new AdminAuthResult(true, "Signed in with Demo Preview account (no database required).", CreateDemoUser());
    }

    public async Task<AdminAuthResult> LoginAsync(AdminLoginDto request)
    {
        if (demoSettings.EnableDemoBypass &&
            string.Equals(request.Email.Trim(), demoSettings.DemoEmail, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(request.Password, demoSettings.DemoPassword, StringComparison.Ordinal))
        {
            return new AdminAuthResult(true, "Signed in with Sample Demo account.", CreateDemoUser());
        }

        try
        {
            var user = await unitOfWork.Admin.GetAdminByEmailAsync(request.Email);
            if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                return new AdminAuthResult(false, "Invalid email or password.");
            }

            if (!user.IsActive)
            {
                return new AdminAuthResult(false, "This staff account is currently inactive. Contact a SuperAdmin.");
            }

            await unitOfWork.Admin.RecordAdminLoginAsync(user.Id);
            return new AdminAuthResult(true, "Login successful.", user);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return new AdminAuthResult(false, "Database is not connected yet. Use the Demo Preview Login button or attach SQL Server.");
        }
    }

    public async Task<AdminAuthResult> RegisterAsync(AdminRegisterDto request, string? configuredInviteCode)
    {
        try
        {
            var totalAdmins = await unitOfWork.Admin.CountAdminsAsync();
            var isFirstAdmin = totalAdmins == 0;

            if (!isFirstAdmin)
            {
                var expectedInvite = string.IsNullOrWhiteSpace(configuredInviteCode) ? demoSettings.InviteCode : configuredInviteCode;
                if (string.IsNullOrWhiteSpace(expectedInvite) ||
                    !string.Equals(request.InviteCode?.Trim(), expectedInvite.Trim(), StringComparison.Ordinal))
                {
                    return new AdminAuthResult(false, "Valid Admin Invite Code is required to register staff accounts.");
                }
            }

            var role = isFirstAdmin ? AdminRoles.SuperAdmin : AdminRoles.Staff;
            var hash = HashPassword(request.Password);

            var created = await unitOfWork.Admin.RegisterAdminAsync(
                request.FullName,
                request.Email,
                request.PhoneNumber,
                hash,
                role,
                isActive: true);

            return new AdminAuthResult(true,
                isFirstAdmin ? "SuperAdmin account created successfully." : "Staff account registered successfully.",
                created);
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            return new AdminAuthResult(false, ex.Message);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return new AdminAuthResult(false, "Database is not connected yet. Use Demo Login on the Sign-In page to preview the Admin Panel.");
        }
    }

    public async Task<AdminActionResult> ChangePasswordAsync(int adminId, AdminChangePasswordDto request)
    {
        if (adminId <= 0)
        {
            return new AdminActionResult(false, "Demo preview account password cannot be edited without a database.");
        }

        var user = await unitOfWork.Admin.GetAdminByIdAsync(adminId);
        if (user is null)
        {
            return new AdminActionResult(false, "Account not found.");
        }

        if (!VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            return new AdminActionResult(false, "Current password is incorrect.");
        }

        var newHash = HashPassword(request.NewPassword);
        await unitOfWork.Admin.UpdateAdminPasswordAsync(adminId, newHash);
        return new AdminActionResult(true, "Password updated successfully.");
    }

    public Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync() =>
        fallback.RunAsync<IReadOnlyList<AdminUserDto>>(
            unitOfWork.Admin.GetAdminUsersAsync,
            () => [CreateDemoUser()]);

    public async Task<AdminActionResult> UpdateAdminUserAsync(int targetId, int actingAdminId, string role, bool isActive)
    {
        if (targetId <= 0)
        {
            return new AdminActionResult(false, "Demo user permissions cannot be modified.");
        }

        if (targetId == actingAdminId && !isActive)
        {
            return new AdminActionResult(false, "You cannot deactivate your own active session account.");
        }

        var safeRole = string.Equals(role, AdminRoles.SuperAdmin, StringComparison.OrdinalIgnoreCase)
            ? AdminRoles.SuperAdmin
            : AdminRoles.Staff;

        await unitOfWork.Admin.UpdateAdminUserStatusAndRoleAsync(targetId, safeRole, isActive);
        return new AdminActionResult(true, "Admin user permissions updated.");
    }

    private AdminUserDto CreateDemoUser() => new()
    {
        Id = 0,
        FullName = "Demo Admin (Preview)",
        Email = demoSettings.DemoEmail,
        PhoneNumber = "8005252168",
        Role = AdminRoles.SuperAdmin,
        IsActive = true,
        LastLoginAt = DateTime.UtcNow,
        CreatedAt = DateTime.UtcNow
    };

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"v1${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split('$');
        if (parts.Length != 3 || parts[0] != "v1")
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
