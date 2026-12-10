using MediatR;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Tickets.GetTicketById;

public sealed class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, TicketDetails?>
{
    private readonly ITicketQueries _tickets;

    public GetTicketByIdHandler(ITicketQueries tickets)
    {
        _tickets = tickets;
    }

    public Task<TicketDetails?> Handle(GetTicketByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _tickets.GetByIdAsync(query.TicketId, cancellationToken);
    }
}
