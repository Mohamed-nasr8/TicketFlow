using TicketFlow.Domain;

namespace TicketFlow.Domain.Tickets;

public sealed class TicketTitleRequiredException : DomainException
{
    public TicketTitleRequiredException()
        : base("A ticket title is required.")
    {
    }
}

public sealed class TicketDescriptionRequiredException : DomainException
{
    public TicketDescriptionRequiredException()
        : base("A ticket description is required.")
    {
    }
}

public sealed class AssigneeRequiredException : DomainException
{
    public AssigneeRequiredException()
        : base("An assignee is required.")
    {
    }
}

public sealed class ResolutionRequiredException : DomainException
{
    public ResolutionRequiredException()
        : base("A closed ticket needs a resolution.")
    {
    }
}

public sealed class TicketAlreadyClosedException : DomainException
{
    public TicketAlreadyClosedException(Guid ticketId)
        : base($"Ticket '{ticketId}' is already closed.")
    {
        TicketId = ticketId;
    }

    public Guid TicketId { get; }
}
