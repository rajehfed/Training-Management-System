using Microsoft.AspNetCore.Mvc;
using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;

namespace TMS.API.Helpers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleResult(ResultBase result, Func<IActionResult>? onSuccess = null)
    {
        if(result.IsSuccess)
            return onSuccess?.Invoke() ?? Ok(result);

        return result.Error?.Type switch
        {
            ErrorType.NotFoundError => NotFound(ToProblem(result, StatusCodes.Status404NotFound)),
            ErrorType.ValidationError => BadRequest(ToProblem(result, StatusCodes.Status400BadRequest)),
            ErrorType.UnauthorizedError => Unauthorized(ToProblem(result, StatusCodes.Status401Unauthorized)),
            ErrorType.ConflictError => Conflict(ToProblem(result, StatusCodes.Status409Conflict)),
            ErrorType.ForbiddenError => StatusCode(403, ToProblem(result, 403)),
            ErrorType.InternalError => StatusCode(StatusCodes.Status500InternalServerError, ToProblem(result, StatusCodes.Status500InternalServerError)),
            _ => BadRequest(ToProblem(result, StatusCodes.Status400BadRequest))
        };

    }

    private static ProblemDetails ToProblem(ResultBase result, int statusCode)
    {
        return new ProblemDetails
        {
            Status = statusCode,
            Title = result.Error?.ErrorCode,
            Detail = result.Error?.Description
        };
    }
}
