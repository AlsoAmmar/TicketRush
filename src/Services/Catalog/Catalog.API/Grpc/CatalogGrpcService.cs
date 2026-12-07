using System.Globalization;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.ValidateSeats;
using Catalog.Domain.Common;
using Common.Result;
using Grpc.Core;
using Protos;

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
            Error error => throw new RpcException(new Status(ToStatusCode(error), error.Description))
        };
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

    private static StatusCode ToStatusCode(Error error)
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