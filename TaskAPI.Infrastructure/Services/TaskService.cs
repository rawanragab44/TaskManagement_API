using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskAPI.Application.DTOs;
using TaskAPI.Application.Interfaces.Repositories;
using TaskAPI.Application.Interfaces.Services;
using TaskAPI.Application.Responses;
using TaskAPI.Domain.Entities;

namespace TaskAPI.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _TaskRepo;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private const string AllTasksCacheKey = "all_tasks";
        public TaskService(ITaskRepository TaskRepo, IMemoryCache cache, IMapper mapper)
        {
            _TaskRepo = TaskRepo;
            _cache = cache;
            _mapper = mapper;
        }



        public async Task<RequestResponse<PagedResult<TaskItemDTO>>> GetAllAsync(
                   string? title = null, DateTime? startDate = null, DateTime? endDate = null, bool? isCompleted = null,
                   int pageNumber = 1, int pageSize = 10)
        {
            var (tasks, totalCount) = await _TaskRepo.GetFilteredAsync(title, startDate, endDate, isCompleted, pageNumber, pageSize);

            var dtoList = _mapper.Map<List<TaskItemDTO>>(tasks);

            var pagedResult = new PagedResult<TaskItemDTO>
            {
                Items = dtoList,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return RequestResponse<PagedResult<TaskItemDTO>>.Ok(pagedResult, "Tasks retrieved successfully");
        }
        public async Task<RequestResponse<TaskItemDTO>> GetByIdAsync(int id)
        {
            var task = await _TaskRepo.GetByIdAsync(id);
            if (task == null)
                return RequestResponse<TaskItemDTO>.Fail("Task not found", Error_Codes.NotFound);

            var dto = _mapper.Map<TaskItemDTO>(task); // ✅ mapping
            return RequestResponse<TaskItemDTO>.Ok(dto, "Task retrieved successfully");
        }

        public async Task<RequestResponse<TaskItemDTO>> CreateAsync(TaskItemDTO dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            if (task.CreatedAt == default)
                task.CreatedAt = DateTime.UtcNow;

            var created = await _TaskRepo.AddAsync(task);

            _cache.Remove(AllTasksCacheKey);

            var resultDto = _mapper.Map<TaskItemDTO>(created);
            return RequestResponse<TaskItemDTO>.Ok(resultDto, "Task created successfully", Error_Codes.Created);
        }

        public async Task<RequestResponse<TaskItemDTO>> UpdateAsync(int id,TaskItemDTO dto)
        {
            var existingTask = await _TaskRepo.GetByIdAsync(id);
            if (existingTask == null)
                return RequestResponse<TaskItemDTO>.Fail("Task not found", Error_Codes.NotFound);

            _mapper.Map(dto, existingTask);
            var updated = await _TaskRepo.UpdateAsync(existingTask);

            _cache.Remove(AllTasksCacheKey);

            var resultDto = _mapper.Map<TaskItemDTO>(updated!);
            return RequestResponse<TaskItemDTO>.Ok(resultDto, "Task updated successfully", Error_Codes.Updated);
        }

        public async Task<RequestResponse<bool>> DeleteAsync(int id)
        {
            var deletedTask = await _TaskRepo.DeleteAsync(id);
            if (!deletedTask)
                return RequestResponse<bool>.Fail("Task not found", Error_Codes.NotFound);

            _cache.Remove(AllTasksCacheKey);
            return RequestResponse<bool>.Ok(true, "Task deleted successfully", Error_Codes.Deleted);
        }

      
    }
}

