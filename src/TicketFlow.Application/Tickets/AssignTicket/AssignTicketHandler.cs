using MediatR;
using TicketFlow.Application.Abstractions;

namespace TicketFlow.Application.Tickets.AssignTicket;

public sealed class AssignTicketHandler : IRequestHandler<AssignTicketCommand>
{
    private readonly ITicketRepository _tickets;

    public AssignTicketHandler(ITicketRepository tickets)
    {
        _tickets = tickets;
    }

    public async Task Handle(AssignTicketCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket = await _tickets.GetByIdAsync(command.TicketId, cancellationToken);
        if (ticket is null)
        {
            throw new TicketNotFoundException(command.TicketId);
        }

        ticket.Assign(command.AssigneeId);
        await _tickets.SaveChangesAsync(cancellationToken);
    }
}
