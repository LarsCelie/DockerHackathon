using DockerHackathon.Core.Domain;
using DockerHackathon.Core.Infrastructure;
namespace DockerHackathon.WebApi.Todos.Endpoints;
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
