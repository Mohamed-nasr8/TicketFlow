using MediatR;

namespace TicketFlow.Application.Tickets.AssignTicket;

public sealed record AssignTicketCommand(Guid TicketId, Guid AssigneeId) : IRequest;
