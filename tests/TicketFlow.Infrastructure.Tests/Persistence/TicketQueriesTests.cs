using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Domain.Tickets;
using TicketFlow.Infrastructure.Persistence;

namespace TicketFlow.Infrastructure.Tests.Persistence;

public sealed class TicketQueriesTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"ticketflow-{Guid.NewGuid():N}.db");
    private readonly DbContextOptions<TicketFlowDbContext> _options;
    private readonly TicketFlowDbContext _context;

    public TicketQueriesTests()
    {
        _options = new DbContextOptionsBuilder<TicketFlowDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;

        _context = new TicketFlowDbContext(_options);
        _context.Database.Migrate();
    }

    [Fact]
    public async Task GetOpen_returns_only_open_tickets_newest_first()
    {
        var older = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc);
        var newer = older.AddHours(1);
        var olderTicket = Ticket.Create("Older printer", "The first printer failed.", older);
        var newerTicket = Ticket.Create("Newer printer", "The second printer failed.", newer);
        var closedTicket = Ticket.Create("Closed printer", "This printer was already fixed.", older);
        closedTicket.Assign(Guid.NewGuid());
        closedTicket.Close("Replaced the toner.", newer);

        var repository = new TicketRepository(_context);
        await repository.AddAsync(olderTicket, CancellationToken.None);
        await repository.AddAsync(newerTicket, CancellationToken.None);
        await repository.AddAsync(closedTicket, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        await using var readContext = new TicketFlowDbContext(_options);
        var openTickets = await new TicketQueries(readContext).GetOpenAsync(CancellationToken.None);

        Assert.Equal(2, openTickets.Count);
        Assert.Equal(newerTicket.Id, openTickets[0].Id);
        Assert.Equal("Newer printer", openTickets[0].Title);
        Assert.Equal(TicketStatus.Open, openTickets[0].Status);
        Assert.Equal(olderTicket.Id, openTickets[1].Id);
    }

    [Fact]
    public async Task GetById_returns_saved_details_and_null_for_an_unknown_id()
    {
        var createdAt = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc);
        var ticket = Ticket.Create("Printer is down", "The office printer does not respond.", createdAt);
        var repository = new TicketRepository(_context);
        await repository.AddAsync(ticket, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        await using var readContext = new TicketFlowDbContext(_options);
        var queries = new TicketQueries(readContext);

        var stored = await queries.GetByIdAsync(ticket.Id, CancellationToken.None);
        var missing = await queries.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.NotNull(stored);
        Assert.Equal(ticket.Id, stored.Id);
        Assert.Equal("Printer is down", stored.Title);
        Assert.Equal("The office printer does not respond.", stored.Description);
        Assert.Equal(TicketStatus.Open, stored.Status);
        Assert.Null(missing);
    }

    public void Dispose()
    {
        _context.Dispose();
        SqliteConnection.ClearAllPools();
        TryDelete(_databasePath);
        TryDelete(_databasePath + "-shm");
        TryDelete(_databasePath + "-wal");
    }

    private static void TryDelete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
