using TicketFlow.Application.Abstractions;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tests.Tickets;

internal sealed class FakeTicketRepository : ITicketRepository
{
    public List<Ticket> Added { get; } = [];

    public int SaveCount { get; private set; }

    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        Added.Add(ticket);
        return Task.CompletedTask;
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var ticket = Added.FirstOrDefault(candidate => candidate.Id == id);
        return Task.FromResult(ticket);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}

internal sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _utcNow;

    public FixedTimeProvider(DateTimeOffset utcNow)
    {
        _utcNow = utcNow;
    }

    public override DateTimeOffset GetUtcNow() => _utcNow;
}
