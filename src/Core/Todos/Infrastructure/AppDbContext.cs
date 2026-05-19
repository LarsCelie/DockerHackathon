using DockerHackathon.Core.Todos.Domain;
using Microsoft.EntityFrameworkCore;

namespace DockerHackathon.Core.Todos.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
}
