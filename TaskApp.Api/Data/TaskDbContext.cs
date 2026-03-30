using Microsoft.EntityFrameworkCore;
using TaskApp.Api.Models;

namespace TaskApp.Api.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
