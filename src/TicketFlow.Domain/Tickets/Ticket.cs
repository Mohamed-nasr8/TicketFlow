namespace TicketFlow.Domain.Tickets;

public sealed class Ticket
{
    private Ticket()
    {
        Title = null!;
        Description = null!;
    }

    private Ticket(
        Guid id,
        string title,
        string description,
        TicketStatus status,
        Guid? assigneeId,
        string? resolution,
        DateTime createdAtUtc,
        DateTime? closedAtUtc)
    {
        Id = id;
        Title = title;
        Description = description;
        Status = status;
        AssigneeId = assigneeId;
        Resolution = resolution;
        CreatedAtUtc = createdAtUtc;
        ClosedAtUtc = closedAtUtc;
    }

    public Guid Id { get; }

    public string Title { get; }

    public string Description { get; }

    public TicketStatus Status { get; private set; }

    public Guid? AssigneeId { get; private set; }

    public string? Resolution { get; private set; }

    public DateTime CreatedAtUtc { get; }

    public DateTime? ClosedAtUtc { get; private set; }

    public static Ticket Create(string title, string description, DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new TicketTitleRequiredException();
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new TicketDescriptionRequiredException();
        }

        return new Ticket(
            Guid.NewGuid(),
            title.Trim(),
            description.Trim(),
            TicketStatus.Open,
            assigneeId: null,
            resolution: null,
            createdAtUtc,
            closedAtUtc: null);
    }

    public void Assign(Guid assigneeId)
    {
        if (assigneeId == Guid.Empty)
        {
            throw new AssigneeRequiredException();
        }

        if (Status == TicketStatus.Closed)
        {
            throw new TicketAlreadyClosedException(Id);
        }

        AssigneeId = assigneeId;
    }

    public void Close(string resolution, DateTime closedAtUtc)
    {
        if (Status == TicketStatus.Closed)
        {
            throw new TicketAlreadyClosedException(Id);
        }

        if (string.IsNullOrWhiteSpace(resolution))
        {
            throw new ResolutionRequiredException();
        }

        Status = TicketStatus.Closed;
        Resolution = resolution.Trim();
        ClosedAtUtc = closedAtUtc;
    }
}
