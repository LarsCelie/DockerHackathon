using DockerHackathon.Core.Infrastructure;
using DockerHackathon.Core.Todos.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DockerHackathon.WebApi.Todos.Endpoints;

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


