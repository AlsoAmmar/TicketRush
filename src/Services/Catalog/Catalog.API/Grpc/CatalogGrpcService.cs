using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.ValidateSeats;
using Common.Result;
using Grpc.Core;
using Protos;

namespace Catalog.API.Grpc;

public class CatalogGrpcService(IQueryHandler<ValidateSeatQuery, Result<ValidateSeatDto?>> handler) : CatalogGrpc.CatalogGrpcBase
{
    public override Task<ValidateSeatResponse> ValidateSeats(ValidateSeatRequest request, ServerCallContext context)
    {
        return base.ValidateSeats(request, context);
    }
}