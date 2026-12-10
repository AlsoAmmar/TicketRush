using System.Globalization;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.ValidateSeats;
using Common.Result;
using Grpc.Core;
using Protos;
using Catalog.API.Extensions;

namespace Catalog.API.Grpc;

public class CatalogGrpcService(IQueryHandler<ValidateSeatQuery, Result<ValidateSeatDto>> handler) : CatalogGrpc.CatalogGrpcBase
{
    public override async Task<ValidateSeatResponse> ValidateSeats(ValidateSeatRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.EventId, out Guid eventId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid event ID"));

        List<Guid> seatIds = new List<Guid>();
        foreach (var id in request.EventSeatIds)
        {
            if (!Guid.TryParse(id, out Guid seatId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid seat IDs"));
            
            seatIds.Add(seatId);
        }

        var query = new ValidateSeatQuery{ EventId = eventId, EventSeatIds = seatIds };
        
        var result = await handler.Handle(query);

        return result! switch
        {
            ValidateSeatDto dto => ToResponse(dto),
            Error error => throw new RpcException(new Status(error.ToStatusCode(), error.Description))
        };
    }

    public override Task<GetSeatPricesResponse> GetSeatPrices(GetSeatPricesRequest request, ServerCallContext context)
    {
        return base.GetSeatPrices(request, context);
    }

    private static ValidateSeatResponse ToResponse(ValidateSeatDto dto)
    {
        var reply = new ValidateSeatResponse
        {
            AllValid = dto.AllValid,
            EventName = dto.EventName,
            StartsAtUtc = dto.StartsAt.ToString("0", CultureInfo.InvariantCulture)
        };
        
        reply.Seats.AddRange(dto.Seats.Select(s => new SeatInfo
        {
            EventSeatId = s.Id.ToString(),
            IsAvailable = s.IsAvailable,
            Number = s.Number,
            Price = s.Price.ToString(CultureInfo.InvariantCulture),
            Row = s.Row,
            Section = s.Section
        }));

        return reply;
    }
}