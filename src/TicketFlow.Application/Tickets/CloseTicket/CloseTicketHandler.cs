using MediatR;
using TicketFlow.Application.Abstractions;

namespace TicketFlow.Application.Tickets.CloseTicket;

public sealed class CloseTicketHandler : IRequestHandler<CloseTicketCommand>
{
    private readonly ITicketRepository _tickets;
    private readonly TimeProvider _clock;

    public CloseTicketHandler(ITicketRepository tickets, TimeProvider clock)
    {
        _tickets = tickets;
        _clock = clock;
    }

    public async Task Handle(CloseTicketCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket = await _tickets.GetByIdAsync(command.TicketId, cancellationToken);
        if (ticket is null)
        {
            throw new TicketNotFoundException(command.TicketId);
        }

        ticket.Close(command.Resolution, _clock.GetUtcNow().UtcDateTime);
        await _tickets.SaveChangesAsync(cancellationToken);
    }
}
