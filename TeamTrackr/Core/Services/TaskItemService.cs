using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TeamTrackr.Data;
using TeamTrackr.Model;
using TeamTrackr.Model.Enum;

namespace TeamTrackr.Core.Services
{
    public class TaskItemService : ITaskItemService
    {
        private readonly IDbContextFactory<TeamTrackrContext> _dbFactory;

        public TaskItemService(IDbContextFactory<TeamTrackrContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            using var context = _dbFactory.CreateDbContext();
            var items = await context.TaskItems.ToListAsync();
            Debug.WriteLine($"Loaded {items.Count} items from DB.");
            return items;
        }

        public async Task<int> GetInCompleteTasksCount()
        {
            using var context = _dbFactory.CreateDbContext();
            return await context.TaskItems.CountAsync(item => item.Status != TaskItemStatus.Completed);

        }


        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            using var context = _dbFactory.CreateDbContext();
            return await context.TaskItems.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> UpdateAsync(TaskItem taskItem)
        {
            using var context = _dbFactory.CreateDbContext();
            context.Attach(taskItem).State = EntityState.Modified;
            try
            {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return await context.TaskItems.AnyAsync(e => e.Id == taskItem.Id);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using var context = _dbFactory.CreateDbContext();
            return await context.TaskItems.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var context = _dbFactory.CreateDbContext();
            var item = await context.TaskItems.FirstOrDefaultAsync(m => m.Id == id);
            if (item is null)
                return false;

            context.TaskItems.Remove(item);
            await context.SaveChangesAsync();
            return true;
        }

    }


}
