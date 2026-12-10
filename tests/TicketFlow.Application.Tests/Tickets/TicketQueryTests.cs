using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Application.Abstractions;
using TicketFlow.Application.Tickets;
using TicketFlow.Application.Tickets.GetOpenTickets;
using TicketFlow.Application.Tickets.GetTicketById;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Application.Tests.Tickets;

public class TicketQueryTests
{
    private static readonly DateTime CreatedAt = new(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task GetTicketById_returns_the_stored_details()
    {
        var details = new TicketDetails(
            Guid.NewGuid(),
            "Printer is down",
            "The office printer does not respond.",
            TicketStatus.Open,
            AssigneeId: null,
            Resolution: null,
            CreatedAt,
            ClosedAtUtc: null);
        var queries = new FakeTicketQueries();
        queries.Details[details.Id] = details;

        var result = await CreateSender(queries).Send(new GetTicketByIdQuery(details.Id));

        Assert.Equal(details, result);
    }

    [Fact]
    public async Task GetTicketById_returns_null_when_the_ticket_is_missing()
    {
        var result = await CreateSender(new FakeTicketQueries()).Send(new GetTicketByIdQuery(Guid.NewGuid()));

        Assert.Null(result);
    }

    [Fact]
    public async Task GetOpenTickets_returns_the_open_list_from_the_read_store()
    {
        var summary = new TicketSummary(Guid.NewGuid(), "Printer is down", TicketStatus.Open, CreatedAt);
        var queries = new FakeTicketQueries();
        queries.OpenTickets.Add(summary);

        var result = await CreateSender(queries).Send(new GetOpenTicketsQuery());

        var stored = Assert.Single(result);
        Assert.Equal(summary, stored);
    }

    private static ISender CreateSender(FakeTicketQueries queries)
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<ITicketQueries>(queries);

        return services.BuildServiceProvider().GetRequiredService<ISender>();
    }
}
