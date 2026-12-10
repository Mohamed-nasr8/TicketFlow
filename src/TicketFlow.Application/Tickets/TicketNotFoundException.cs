namespace TicketFlow.Application.Tickets;

public sealed class TicketNotFoundException : Exception
{
    public TicketNotFoundException(Guid ticketId)
        : base($"Ticket '{ticketId}' was not found.")
    {
        TicketId = ticketId;
    }

    public Guid TicketId { get; }
}
