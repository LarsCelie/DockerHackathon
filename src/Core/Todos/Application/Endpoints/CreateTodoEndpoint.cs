using DockerHackathon.Core.Todos.Domain;
using DockerHackathon.Core.Todos.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DockerHackathon.Core.Todos.Application.Endpoints;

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

public sealed record CreateTodoRequest(string Title);

