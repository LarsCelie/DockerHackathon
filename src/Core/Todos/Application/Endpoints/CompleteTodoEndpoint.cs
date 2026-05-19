using DockerHackathon.Core.Todos.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DockerHackathon.Core.Todos.Application.Endpoints;
public static class CompleteTodoEndpoint
{
    public static RouteGroupBuilder MapCompleteTodoEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:int}/complete", async (int id, AppDbContext db) =>
            {
                var item = await db.TodoItems.FindAsync(id);
                if (item is null)
                {
                    return Results.NotFound();
                }
                item.IsDone = true;
                await db.SaveChangesAsync();
                return Results.Ok(item);
            })
            .WithName("CompleteTodo");
        return group;
    }
}
