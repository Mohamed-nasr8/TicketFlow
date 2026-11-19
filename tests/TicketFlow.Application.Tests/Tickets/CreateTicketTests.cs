using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets.CreateTicket;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tests.Tickets;

public class CreateTicketTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Send_persists_a_new_open_ticket()
    {
        var repository = new FakeTicketRepository();
        var sender = CreateSender(repository);

        var id = await sender.Send(new CreateTicketCommand("  Printer is down  ", "  Paper jam in room 2  "));

        var ticket = Assert.Single(repository.Added);
        Assert.Equal(id, ticket.Id);
        Assert.Equal("Printer is down", ticket.Title);
        Assert.Equal("Paper jam in room 2", ticket.Description);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.AssigneeId);
        Assert.Equal(CreatedAt.UtcDateTime, ticket.CreatedAtUtc);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task Send_rejects_a_blank_title_before_saving()
    {
        var repository = new FakeTicketRepository();
        var sender = CreateSender(repository);

        await Assert.ThrowsAsync<ValidationException>(() =>
            sender.Send(new CreateTicketCommand("   ", "Paper jam in room 2")));

        Assert.Empty(repository.Added);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public void Validator_rejects_a_title_that_is_too_long()
    {
        var validator = new CreateTicketCommandValidator();
        var command = new CreateTicketCommand(
            new string('a', CreateTicketCommandValidator.TitleMaxLength + 1),
            "Paper jam in room 2");

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateTicketCommand.Title));
    }

    [Fact]
    public void Validator_rejects_a_description_that_is_too_long()
    {
        var validator = new CreateTicketCommandValidator();
        var command = new CreateTicketCommand(
            "Printer is down",
            new string('a', CreateTicketCommandValidator.DescriptionMaxLength + 1));

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateTicketCommand.Description));
    }

    private static ISender CreateSender(FakeTicketRepository repository)
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<ITicketRepository>(repository);
        services.AddSingleton<TimeProvider>(new FixedTimeProvider(CreatedAt));

        return services.BuildServiceProvider().GetRequiredService<ISender>();
    }
}
