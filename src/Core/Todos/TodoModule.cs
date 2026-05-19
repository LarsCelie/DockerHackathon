using DockerHackathon.Core.Todos.Application.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace DockerHackathon.Core.Todos;

public static class TodoModule
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/todos")
            .MapGetTodosEndpoint()
            .MapGetTodoByIdEndpoint()
            .MapCreateTodoEndpoint()
            .MapCompleteTodoEndpoint();
    }
}
