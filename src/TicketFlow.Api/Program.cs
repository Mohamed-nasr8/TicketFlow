using System.Text.Json.Serialization;
using TicketFlow.Api;
using TicketFlow.Application;
using TicketFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddExceptionHandler<TicketExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

await app.Services.ApplyDatabaseMigrationsAsync();

app.MapGet("/health", () => Results.Ok(new
{
    name = "TicketFlow",
    status = "running"
}));
app.MapTicketEndpoints();

app.Run();

public partial class Program;
