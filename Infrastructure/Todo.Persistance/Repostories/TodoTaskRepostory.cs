using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;
using Todo.Domain.Interfaces;


namespace Todo.Persistance.Repositories
{
    public class TodoTaskRepository : ITodoTaskRepository
    {
        private readonly TodoDbContext _context;

        public TodoTaskRepository(TodoDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TodoTask task)
        {
            await _context.TodoTasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TodoTask>> GetAllAsync()
        {
            return await _context.TodoTasks.ToListAsync();
        }

        public async Task<TodoTask?> GetByIdAsync(Guid id)
        {
            return await _context.TodoTasks
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(TodoTask task)
        {
            _context.TodoTasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await GetByIdAsync(id);
            if (task == null)
                return;

            _context.TodoTasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
