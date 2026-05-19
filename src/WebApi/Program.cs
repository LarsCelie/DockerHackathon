using DockerHackathon.Core.Infrastructure;
using DockerHackathon.Core.Todos.Infrastructure;
using DockerHackathon.WebApi.Todos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("appdb")
    ?? "Host=localhost;Port=5432;Database=appdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapTodoEndpoints();

app.MapDefaultEndpoints();

app.Run();

