using Accounting.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult HandleResult(Result result)
    {
        return result.Succeeded
            ? NoContent()
            : BadRequest(new { error = result.Error });
    }

    protected IActionResult HandleResult<T>(Result<T> result, Func<T, IActionResult>? onSuccess = null)
    {
        if (result.Succeeded && result.Value is not null)
        {
            return onSuccess?.Invoke(result.Value) ?? Ok(result.Value);
        }

        return BadRequest(new { error = result.Error });
    }
}
