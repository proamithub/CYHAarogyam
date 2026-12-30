using CYHAarogyam.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

/// <summary>
/// Shared helper base for versioned v1 API controllers returning consistent ApiResponse envelopes.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> Success<T>(T data, string message = "Success") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> SuccessOrNotFound<T>(T? data, string notFoundMessage) where T : class =>
        data is null
            ? NotFound(ApiResponse<T>.Fail(notFoundMessage))
            : Ok(ApiResponse<T>.Ok(data));
}
