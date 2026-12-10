using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Abstractions;

public interface ITicketQueries
{
    Task<TicketDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketSummary>> GetOpenAsync(CancellationToken cancellationToken);
}
