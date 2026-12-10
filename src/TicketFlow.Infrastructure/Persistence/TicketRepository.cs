using Microsoft.EntityFrameworkCore;
using TicketFlow.Application.Abstractions;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Infrastructure.Persistence;

public sealed class TicketRepository : ITicketRepository
{
    private readonly TicketFlowDbContext _context;

    public TicketRepository(TicketFlowDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        await _context.Tickets.AddAsync(ticket, cancellationToken);
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Tickets.FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
