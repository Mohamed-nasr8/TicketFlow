using MediatR;
using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Tickets.GetTicketById;

public sealed record GetTicketByIdQuery(Guid TicketId) : IRequest<TicketDetails?>;
