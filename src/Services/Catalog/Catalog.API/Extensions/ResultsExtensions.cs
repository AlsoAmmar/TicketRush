using Catalog.Domain.Common;
using Common.Result;

namespace Catalog.API.Extensions;

public static class ResultsExtensions
{
    public static IResult Match(this Error error)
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
}