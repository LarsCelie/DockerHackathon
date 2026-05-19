using DockerHackathon.Core.Infrastructure;
using DockerHackathon.Core.Todos.Domain;
using DockerHackathon.Core.Todos.Infrastructure;

namespace DockerHackathon.WebApi.Todos.Endpoints;

public static class CreateTodoEndpoint
{
    public static RouteGroupBuilder MapCreateTodoEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (CreateTodoRequest request, AppDbContext db) =>
        {
            var item = new TodoItem { Title = request.Title };
            db.TodoItems.Add(item);
            await db.SaveChangesAsync();
            return Results.Created($"/todos/{item.Id}", item);
        })
        .WithName("CreateTodo");

        return group;
    }
}
public record CreateTodoRequest(string Title);
