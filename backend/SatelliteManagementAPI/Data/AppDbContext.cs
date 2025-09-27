using Microsoft.EntityFrameworkCore;
using SatelliteManagementAPI.Models;

namespace SatelliteManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Student> Students { get; set; }
        public DbSet<Todo> Todos { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
    }
}
