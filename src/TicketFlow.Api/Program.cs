using TicketFlow.Application;
using TicketFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

await app.Services.ApplyDatabaseMigrationsAsync();

app.MapGet("/", () => Results.Ok(new
{
    name = "TicketFlow",
    status = "running"
}));

app.Run();
