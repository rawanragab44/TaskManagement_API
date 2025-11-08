using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskAPI.Domain.Entities;

namespace TaskAPI.Application.Interfaces.Repositories
{
    public interface ITaskRepository
    {
        Task<(List<TaskItem> Tasks, int TotalCount)> GetFilteredAsync(
                   string? title,
                   DateTime? startDate,
                   DateTime? endDate,
                   bool? isCompleted,
                   int pageNumber = 1,
                   int pageSize = 10); Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task<TaskItem?> UpdateAsync(TaskItem task);
        Task<bool> DeleteAsync(int id);
    }
}
