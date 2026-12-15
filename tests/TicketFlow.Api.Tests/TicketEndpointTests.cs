using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace TicketFlow.Api.Tests;

public sealed class TicketEndpointTests : IAsyncLifetime
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"ticketflow-api-{Guid.NewGuid():N}.db");
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public Task InitializeAsync()
    {
        var connectionString = $"Data Source={_databasePath}";
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:TicketFlow", connectionString);
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:TicketFlow"] = connectionString
                });
            });
        });
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Create_then_get_returns_an_open_ticket()
    {
        var created = await CreateTicketAsync("Printer is down", "The office printer does not respond.");

        var response = await _client.GetAsync($"/tickets/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ticket = await response.Content.ReadFromJsonAsync<TicketResponse>();
        Assert.NotNull(ticket);
        Assert.Equal(created.Id, ticket.Id);
        Assert.Equal("Printer is down", ticket.Title);
        Assert.Equal("Open", ticket.Status);
    }

    [Fact]
    public async Task Create_rejects_a_blank_title()
    {
        var response = await _client.PostAsJsonAsync("/tickets", new { title = "   ", description = "Paper jam" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_returns_not_found_for_an_unknown_ticket()
    {
        var response = await _client.GetAsync($"/tickets/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Assign_and_close_remove_the_ticket_from_the_open_list()
    {
        var first = await CreateTicketAsync("Older printer", "The first printer failed.");
        var second = await CreateTicketAsync("Newer printer", "The second printer failed.");
        var assigneeId = Guid.NewGuid();

        var assign = await _client.PostAsJsonAsync($"/tickets/{first.Id}/assign", new { assigneeId });
        var close = await _client.PostAsJsonAsync(
            $"/tickets/{first.Id}/close",
            new { resolution = "Replaced the toner." });
        var closedAssign = await _client.PostAsJsonAsync(
            $"/tickets/{first.Id}/assign",
            new { assigneeId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.NoContent, assign.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, close.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, closedAssign.StatusCode);

        var open = await _client.GetFromJsonAsync<List<OpenTicketResponse>>("/tickets/open");
        Assert.NotNull(open);
        Assert.Contains(open, ticket => ticket.Id == second.Id);
        Assert.DoesNotContain(open, ticket => ticket.Id == first.Id);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        SqliteConnection.ClearAllPools();
        TryDelete(_databasePath);
        TryDelete(_databasePath + "-shm");
        TryDelete(_databasePath + "-wal");
    }

    private async Task<CreatedTicketResponse> CreateTicketAsync(string title, string description)
    {
        var response = await _client.PostAsJsonAsync("/tickets", new { title, description });
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CreatedTicketResponse>();
        Assert.NotNull(created);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return created;
    }

    private static void TryDelete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private sealed record CreatedTicketResponse(Guid Id);

    private sealed record TicketResponse(Guid Id, string Title, string Status);

    private sealed record OpenTicketResponse(Guid Id, string Title);
}
