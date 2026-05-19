using DockerHackathon.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DockerHackathon.Core.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
}
