using DockerHackathon.Core.Todos.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace DockerHackathon.Core.Application.Todos.Endpoints;

public static class GetTodosEndpoint
{
    public static RouteGroupBuilder MapGetTodosEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (AppDbContext db) =>
                await db.TodoItems.ToListAsync())
            .WithName("GetTodos");

        return group;
    }
}

