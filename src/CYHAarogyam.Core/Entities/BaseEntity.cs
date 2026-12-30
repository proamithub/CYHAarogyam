namespace CYHAarogyam.Core.Entities;

/// <summary>
/// Shared audit columns used across CYHAarogyam database tables.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
