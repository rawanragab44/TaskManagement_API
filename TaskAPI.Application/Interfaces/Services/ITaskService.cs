using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskAPI.Application.DTOs;
using TaskAPI.Application.Responses;

namespace TaskAPI.Application.Interfaces.Services
{
    public interface ITaskService
    {
        Task<RequestResponse<PagedResult<TaskItemDTO>>> GetAllAsync(
                   string? title = null,
                   DateTime? startDate = null,
                   DateTime? endDate = null,
                   bool? isCompleted = null,
                   int pageNumber = 1,
                   int pageSize = 10); Task<RequestResponse<TaskItemDTO>> GetByIdAsync(int id);
        Task<RequestResponse<TaskItemDTO>> CreateAsync(TaskItemDTO taskItemDto);
        Task<RequestResponse<TaskItemDTO>> UpdateAsync(int id, TaskItemDTO taskItemDto);
        Task<RequestResponse<bool>> DeleteAsync(int id);


    }
}
