using Microsoft.EntityFrameworkCore;
using aspnet_api.Models;

namespace aspnet_api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
