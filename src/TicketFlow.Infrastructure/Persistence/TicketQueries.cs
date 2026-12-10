using Microsoft.EntityFrameworkCore;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Infrastructure.Persistence;

public sealed class TicketQueries : ITicketQueries
{
    private readonly TicketFlowDbContext _context;

    public TicketQueries(TicketFlowDbContext context)
    {
        _context = context;
    }

    public Task<TicketDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.Id == id)
            .Select(ticket => new TicketDetails(
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.AssigneeId,
                ticket.Resolution,
                ticket.CreatedAtUtc,
                ticket.ClosedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TicketSummary>> GetOpenAsync(CancellationToken cancellationToken)
    {
        return await _context.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.Status == TicketStatus.Open)
            .OrderByDescending(ticket => ticket.CreatedAtUtc)
            .Select(ticket => new TicketSummary(
                ticket.Id,
                ticket.Title,
                ticket.Status,
                ticket.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
