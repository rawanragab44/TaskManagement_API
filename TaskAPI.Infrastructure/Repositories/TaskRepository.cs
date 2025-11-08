using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskAPI.Application.Interfaces.Repositories;
using TaskAPI.Domain.Entities;
using TaskAPI.Infrastructure.DataContext;

namespace TaskAPI.Infrastructure.Repositories
{
    public class TaskRepository: ITaskRepository
    {
        private readonly ApplicationDbContext _appContext;
        public TaskRepository(ApplicationDbContext appContext)
        {
            _appContext = appContext;
        }


        public async Task<(List<TaskItem> Tasks, int TotalCount)> GetFilteredAsync(
          string? title, DateTime? startDate, DateTime? endDate, bool? isCompleted,
          int pageNumber = 1, int pageSize = 10)
        {
            var query = _appContext.TaskItems.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(title))
                query = query.Where(t => t.Title.Contains(title));

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date <= endDate.Value.Date);

            if (isCompleted.HasValue)
                query = query.Where(t => t.IsCompleted == isCompleted.Value);

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (tasks, totalCount);
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
            => await _appContext.TaskItems.FindAsync(id);

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _appContext.TaskItems.Add(task);
            await _appContext.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> UpdateAsync(TaskItem task)
        {
            var existing = await _appContext.TaskItems.FindAsync(task.Id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.DueDate = task.DueDate;
            existing.IsCompleted = task.IsCompleted;

            await _appContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _appContext.TaskItems.FindAsync(id);
            if (existing == null) return false;
            _appContext.TaskItems.Remove(existing);
            await _appContext.SaveChangesAsync();
            return true;
        }
    }
}
