using DockerHackathon.WebApi.Todos.Endpoints;
namespace DockerHackathon.WebApi.Todos;
public static class TodoModule
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/todos")
            .WithTags("Todos")
            .MapGetTodosEndpoint()
            .MapGetTodoByIdEndpoint()
            .MapCreateTodoEndpoint()
            .MapCompleteTodoEndpoint();
    }
}
