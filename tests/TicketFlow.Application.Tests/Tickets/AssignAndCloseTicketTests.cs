using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;
using TicketFlow.Application.Tickets.AssignTicket;
using TicketFlow.Application.Tickets.CloseTicket;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tests.Tickets;

public class AssignAndCloseTicketTests
{
    private static readonly DateTimeOffset ClosedAt = new(2026, 11, 23, 11, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Assign_sets_the_assignee_and_saves()
    {
        var ticket = OpenTicket();
        var repository = RepositoryWith(ticket);
        var assigneeId = Guid.NewGuid();

        await CreateSender(repository).Send(new AssignTicketCommand(ticket.Id, assigneeId));

        Assert.Equal(assigneeId, ticket.AssigneeId);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task Assign_rejects_a_missing_ticket_before_saving()
    {
        var repository = new FakeTicketRepository();
        var missingId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<TicketNotFoundException>(() =>
            CreateSender(repository).Send(new AssignTicketCommand(missingId, Guid.NewGuid())));

        Assert.Equal(missingId, exception.TicketId);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task Assign_rejects_an_empty_assignee_before_saving()
    {
        var ticket = OpenTicket();
        var repository = RepositoryWith(ticket);

        await Assert.ThrowsAsync<ValidationException>(() =>
            CreateSender(repository).Send(new AssignTicketCommand(ticket.Id, Guid.Empty)));

        Assert.Null(ticket.AssigneeId);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task Assign_rejects_a_closed_ticket_before_saving()
    {
        var ticket = OpenTicket();
        ticket.Close("Already fixed.", ClosedAt.UtcDateTime);
        var repository = RepositoryWith(ticket);

        var exception = await Assert.ThrowsAsync<TicketAlreadyClosedException>(() =>
            CreateSender(repository).Send(new AssignTicketCommand(ticket.Id, Guid.NewGuid())));

        Assert.Equal(ticket.Id, exception.TicketId);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task Close_stores_the_resolution_and_saves()
    {
        var ticket = OpenTicket();
        var repository = RepositoryWith(ticket);

        await CreateSender(repository).Send(new CloseTicketCommand(ticket.Id, "  Replaced the toner.  "));

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal("Replaced the toner.", ticket.Resolution);
        Assert.Equal(ClosedAt.UtcDateTime, ticket.ClosedAtUtc);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task Close_rejects_a_missing_ticket_before_saving()
    {
        var repository = new FakeTicketRepository();

        await Assert.ThrowsAsync<TicketNotFoundException>(() =>
            CreateSender(repository).Send(new CloseTicketCommand(Guid.NewGuid(), "Replaced the toner.")));

        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task Close_rejects_a_blank_resolution_before_saving()
    {
        var ticket = OpenTicket();
        var repository = RepositoryWith(ticket);

        await Assert.ThrowsAsync<ValidationException>(() =>
            CreateSender(repository).Send(new CloseTicketCommand(ticket.Id, "   ")));

        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task Close_rejects_a_ticket_that_is_already_closed()
    {
        var ticket = OpenTicket();
        ticket.Close("Already fixed.", ClosedAt.UtcDateTime.AddHours(-1));
        var repository = RepositoryWith(ticket);

        await Assert.ThrowsAsync<TicketAlreadyClosedException>(() =>
            CreateSender(repository).Send(new CloseTicketCommand(ticket.Id, "Tried again.")));

        Assert.Equal("Already fixed.", ticket.Resolution);
        Assert.Equal(0, repository.SaveCount);
    }

    private static Ticket OpenTicket()
    {
        return Ticket.Create("Printer is down", "The office printer does not respond.", ClosedAt.UtcDateTime.AddHours(-2));
    }

    private static FakeTicketRepository RepositoryWith(Ticket ticket)
    {
        var repository = new FakeTicketRepository();
        repository.Added.Add(ticket);
        return repository;
    }

    private static ISender CreateSender(FakeTicketRepository repository)
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<ITicketRepository>(repository);
        services.AddSingleton<TimeProvider>(new FixedTimeProvider(ClosedAt));

        return services.BuildServiceProvider().GetRequiredService<ISender>();
    }
}
