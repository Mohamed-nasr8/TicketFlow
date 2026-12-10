using MediatR;
using TicketFlow.Application.Tickets;

namespace TicketFlow.Application.Tickets.GetOpenTickets;

public sealed record GetOpenTicketsQuery : IRequest<IReadOnlyList<TicketSummary>>;
