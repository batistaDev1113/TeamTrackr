using TeamTrackr.Model;

namespace TeamTrackr.Core.Services
{
    public interface ITaskItemService
    {
        Task<List<TaskItem>> GetAllAsync();
        Task<int> GetInCompleteTasksCount();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(TaskItem taskItem);
        Task<bool> ExistsAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
