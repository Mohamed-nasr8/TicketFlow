using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketFlow.Infrastructure.Persistence;

public sealed class TicketFlowDbContextFactory : IDesignTimeDbContextFactory<TicketFlowDbContext>
{
    public TicketFlowDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TicketFlowDbContext>()
            .UseSqlite("Data Source=ticketflow.db")
            .Options;

        return new TicketFlowDbContext(options);
    }
}
