using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tickets;

public sealed record TicketSummary(
    Guid Id,
    string Title,
    TicketStatus Status,
    DateTime CreatedAtUtc);
