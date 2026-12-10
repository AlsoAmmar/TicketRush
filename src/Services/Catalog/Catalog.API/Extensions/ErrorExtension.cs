using Catalog.Domain.Common;
using Common.Result;
using Grpc.Core;

namespace Catalog.API.Extensions;

public static class ErrorExtension
{
    internal static IResult Match(this Error error)
    {
        return Results.Problem(
            statusCode: error.Code switch
            {
                ErrorCodes.NotFoundCode => StatusCodes.Status404NotFound,
                ErrorCodes.AlreadyCancelledCode => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            },
            title: error.Code,
            detail: error.Description);
    }
    
    internal static StatusCode ToStatusCode(this Error error)
    {
        return error.Code switch
        {
            ErrorCodes.NotFoundCode => StatusCode.NotFound,
            ErrorCodes.AlreadyCancelledCode => StatusCode.Cancelled,
            ErrorCodes.NoSeatsRequestedCode => StatusCode.InvalidArgument,
            _ => StatusCode.Internal
        };
    }
}