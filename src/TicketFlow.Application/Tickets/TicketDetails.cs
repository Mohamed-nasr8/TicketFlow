using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tickets;

public sealed record TicketDetails(
    Guid Id,
    string Title,
    string Description,
    TicketStatus Status,
    Guid? AssigneeId,
    string? Resolution,
    DateTime CreatedAtUtc,
    DateTime? ClosedAtUtc);
