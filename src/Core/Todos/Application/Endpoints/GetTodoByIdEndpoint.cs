using DockerHackathon.Core.Todos.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DockerHackathon.Core.Application.Todos.Endpoints;

public static class GetTodoByIdEndpoint
{
    public static RouteGroupBuilder MapGetTodoByIdEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
                await db.TodoItems.FindAsync(id) is { } item
                    ? Results.Ok(item)
                    : Results.NotFound())
            .WithName("GetTodoById");

        return group;
    }
}

