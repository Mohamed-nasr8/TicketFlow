using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Tests.Tickets;

internal sealed class FakeTicketQueries : ITicketQueries
{
    public Dictionary<Guid, TicketDetails> Details { get; } = [];

    public List<TicketSummary> OpenTickets { get; } = [];

    public Task<TicketDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Details.TryGetValue(id, out var details);
        return Task.FromResult(details);
    }

    public Task<IReadOnlyList<TicketSummary>> GetOpenAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<TicketSummary>>(OpenTickets);
    }
}
