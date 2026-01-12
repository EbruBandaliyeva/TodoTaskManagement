using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;

namespace Todo.Persistance
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
        {

        }
        public DbSet<TodoTask> TodoTasks { get; set; }
    }
}
