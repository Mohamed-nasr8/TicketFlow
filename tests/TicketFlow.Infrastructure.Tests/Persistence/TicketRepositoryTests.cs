using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Domain.Tickets;
using TicketFlow.Infrastructure.Persistence;

namespace TicketFlow.Infrastructure.Tests.Persistence;

public sealed class TicketRepositoryTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"ticketflow-{Guid.NewGuid():N}.db");
    private readonly DbContextOptions<TicketFlowDbContext> _options;
    private readonly TicketFlowDbContext _context;
    private readonly TicketRepository _repository;

    public TicketRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<TicketFlowDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;

        _context = new TicketFlowDbContext(_options);
        _context.Database.Migrate();
        _repository = new TicketRepository(_context);
    }

    [Fact]
    public async Task Add_saves_an_open_ticket_that_can_be_read_back()
    {
        var createdAt = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc);
        var ticket = Ticket.Create("Printer is down", "The office printer does not respond.", createdAt);

        await _repository.AddAsync(ticket, CancellationToken.None);
        await _repository.SaveChangesAsync(CancellationToken.None);

        await using var readContext = new TicketFlowDbContext(_options);
        var stored = await new TicketRepository(readContext).GetByIdAsync(ticket.Id, CancellationToken.None);

        Assert.NotNull(stored);
        Assert.Equal(ticket.Id, stored.Id);
        Assert.Equal("Printer is down", stored.Title);
        Assert.Equal("The office printer does not respond.", stored.Description);
        Assert.Equal(TicketStatus.Open, stored.Status);
        Assert.Null(stored.AssigneeId);
        Assert.Null(stored.Resolution);
        Assert.Equal(createdAt, stored.CreatedAtUtc);
        Assert.Null(stored.ClosedAtUtc);
    }

    [Fact]
    public async Task Save_stores_assignee_and_resolution()
    {
        var createdAt = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc);
        var closedAt = createdAt.AddHours(2);
        var assigneeId = Guid.NewGuid();
        var ticket = Ticket.Create("Printer is down", "The office printer does not respond.", createdAt);
        ticket.Assign(assigneeId);
        ticket.Close("Replaced the toner.", closedAt);

        await _repository.AddAsync(ticket, CancellationToken.None);
        await _repository.SaveChangesAsync(CancellationToken.None);

        await using var readContext = new TicketFlowDbContext(_options);
        var stored = await new TicketRepository(readContext).GetByIdAsync(ticket.Id, CancellationToken.None);

        Assert.NotNull(stored);
        Assert.Equal(assigneeId, stored.AssigneeId);
        Assert.Equal(TicketStatus.Closed, stored.Status);
        Assert.Equal("Replaced the toner.", stored.Resolution);
        Assert.Equal(closedAt, stored.ClosedAtUtc);
    }

    [Fact]
    public async Task Save_updates_an_existing_ticket_after_assign_and_close()
    {
        var createdAt = new DateTime(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc);
        var closedAt = createdAt.AddHours(2);
        var assigneeId = Guid.NewGuid();
        var ticket = Ticket.Create("Printer is down", "The office printer does not respond.", createdAt);

        await _repository.AddAsync(ticket, CancellationToken.None);
        await _repository.SaveChangesAsync(CancellationToken.None);

        var stored = await _repository.GetByIdAsync(ticket.Id, CancellationToken.None);
        Assert.NotNull(stored);
        stored.Assign(assigneeId);
        stored.Close("Replaced the toner.", closedAt);
        await _repository.SaveChangesAsync(CancellationToken.None);

        await using var readContext = new TicketFlowDbContext(_options);
        var updated = await new TicketRepository(readContext).GetByIdAsync(ticket.Id, CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal(assigneeId, updated.AssigneeId);
        Assert.Equal(TicketStatus.Closed, updated.Status);
        Assert.Equal("Replaced the toner.", updated.Resolution);
        Assert.Equal(closedAt, updated.ClosedAtUtc);
    }

    [Fact]
    public async Task GetById_returns_null_when_the_ticket_was_never_saved()
    {
        var stored = await _repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(stored);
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
