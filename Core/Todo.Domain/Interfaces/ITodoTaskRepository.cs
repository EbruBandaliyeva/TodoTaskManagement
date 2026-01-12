using Todo.Domain.Entities;

namespace Todo.Domain.Interfaces
{
    public interface ITodoTaskRepository
    {
        Task AddAsync(TodoTask task);
        Task<TodoTask?> GetByIdAsync(Guid id);
        Task<List<TodoTask>> GetAllAsync();
        Task UpdateAsync(TodoTask task);
        Task DeleteAsync(Guid id);
    }
}
