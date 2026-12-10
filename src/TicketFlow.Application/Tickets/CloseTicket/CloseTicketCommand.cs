using MediatR;

namespace TicketFlow.Application.Tickets.CloseTicket;

public sealed record CloseTicketCommand(Guid TicketId, string Resolution) : IRequest;
