using MediatR;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Tickets.GetOpenTickets;

public sealed class GetOpenTicketsHandler : IRequestHandler<GetOpenTicketsQuery, IReadOnlyList<TicketSummary>>
{
    private readonly ITicketQueries _tickets;

    public GetOpenTicketsHandler(ITicketQueries tickets)
    {
        _tickets = tickets;
    }

    public Task<IReadOnlyList<TicketSummary>> Handle(
        GetOpenTicketsQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _tickets.GetOpenAsync(cancellationToken);
    }
}
