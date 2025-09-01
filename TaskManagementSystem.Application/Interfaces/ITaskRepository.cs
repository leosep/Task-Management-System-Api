using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Task>> GetAllAsync(bool? isCompleted = null, DateTime? dueDate = null);
        Task<Task> GetByIdAsync(Guid id);
        Task<Guid> AddAsync(Task task);
        System.Threading.Tasks.Task UpdateAsync(Task task);
        System.Threading.Tasks.Task DeleteAsync(Guid id);
    }
}