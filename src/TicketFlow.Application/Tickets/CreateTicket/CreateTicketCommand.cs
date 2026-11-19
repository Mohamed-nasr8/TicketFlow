using MediatR;

namespace TicketFlow.Application.Tickets.CreateTicket;

public sealed record CreateTicketCommand(string Title, string Description) : IRequest<Guid>;
