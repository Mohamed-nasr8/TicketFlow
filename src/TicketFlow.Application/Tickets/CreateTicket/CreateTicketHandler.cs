using MediatR;
using TicketFlow.Application.Abstractions;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tickets.CreateTicket;

public sealed class CreateTicketHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly ITicketRepository _tickets;
    private readonly TimeProvider _clock;

    public CreateTicketHandler(ITicketRepository tickets, TimeProvider clock)
    {
        _tickets = tickets;
        _clock = clock;
    }

    public async Task<Guid> Handle(CreateTicketCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket = Ticket.Create(
            command.Title,
            command.Description,
            _clock.GetUtcNow().UtcDateTime);

        await _tickets.AddAsync(ticket, cancellationToken);
        await _tickets.SaveChangesAsync(cancellationToken);

        return ticket.Id;
    }
}
