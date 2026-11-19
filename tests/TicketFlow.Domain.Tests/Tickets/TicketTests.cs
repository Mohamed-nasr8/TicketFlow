using TicketFlow.Domain.Tickets;

namespace TicketFlow.Domain.Tests.Tickets;

public class TicketTests
{
    private static readonly DateTime CreatedAt = new(2026, 11, 19, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_starts_as_open()
    {
        var ticket = CreateTicket();

        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal("Printer is down", ticket.Title);
        Assert.Equal("The office printer does not respond.", ticket.Description);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.AssigneeId);
        Assert.Null(ticket.Resolution);
        Assert.Equal(CreatedAt, ticket.CreatedAtUtc);
        Assert.Null(ticket.ClosedAtUtc);
    }

    [Fact]
    public void Create_trims_title_and_description()
    {
        var ticket = Ticket.Create("  Printer is down  ", "  The office printer does not respond.  ", CreatedAt);

        Assert.Equal("Printer is down", ticket.Title);
        Assert.Equal("The office printer does not respond.", ticket.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_blank_title(string? title)
    {
        var exception = Assert.Throws<TicketTitleRequiredException>(() =>
            Ticket.Create(title!, "The office printer does not respond.", CreatedAt));

        Assert.Equal("A ticket title is required.", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_blank_description(string? description)
    {
        var exception = Assert.Throws<TicketDescriptionRequiredException>(() =>
            Ticket.Create("Printer is down", description!, CreatedAt));

        Assert.Equal("A ticket description is required.", exception.Message);
    }

    [Fact]
    public void Assign_sets_assignee_when_ticket_is_open()
    {
        var ticket = CreateTicket();
        var assigneeId = Guid.NewGuid();

        ticket.Assign(assigneeId);

        Assert.Equal(assigneeId, ticket.AssigneeId);
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }

    [Fact]
    public void Assign_rejects_empty_assignee()
    {
        var ticket = CreateTicket();

        var exception = Assert.Throws<AssigneeRequiredException>(() => ticket.Assign(Guid.Empty));

        Assert.Equal("An assignee is required.", exception.Message);
        Assert.Null(ticket.AssigneeId);
    }

    [Fact]
    public void Assign_rejects_closed_ticket()
    {
        var ticket = CreateTicket();
        ticket.Close("Password reset", CreatedAt.AddHours(1));

        var exception = Assert.Throws<TicketAlreadyClosedException>(() => ticket.Assign(Guid.NewGuid()));

        Assert.Equal(ticket.Id, exception.TicketId);
    }

    [Fact]
    public void Close_stores_resolution_and_time()
    {
        var ticket = CreateTicket();
        var closedAt = CreatedAt.AddHours(2);

        ticket.Close("  Password reset  ", closedAt);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal("Password reset", ticket.Resolution);
        Assert.Equal(closedAt, ticket.ClosedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Close_rejects_blank_resolution(string? resolution)
    {
        var ticket = CreateTicket();

        var exception = Assert.Throws<ResolutionRequiredException>(() => ticket.Close(resolution!, CreatedAt));

        Assert.Equal("A closed ticket needs a resolution.", exception.Message);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.ClosedAtUtc);
    }

    [Fact]
    public void Close_rejects_ticket_that_is_already_closed()
    {
        var ticket = CreateTicket();
        ticket.Close("Password reset", CreatedAt.AddHours(1));

        var exception = Assert.Throws<TicketAlreadyClosedException>(() =>
            ticket.Close("Tried to close again", CreatedAt.AddHours(3)));

        Assert.Equal(ticket.Id, exception.TicketId);
        Assert.Equal("Password reset", ticket.Resolution);
    }

    private static Ticket CreateTicket()
    {
        return Ticket.Create("Printer is down", "The office printer does not respond.", CreatedAt);
    }
}
