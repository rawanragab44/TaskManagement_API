using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.ComponentModel.DataAnnotations;
using TaskAPI.Application.DTOs;
using TaskAPI.Application.Interfaces.Services;
using TaskAPI.Application.Responses;

namespace TaskAPi.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly IValidator<TaskItemDTO> _validator;

        public TasksController(ITaskService service, IValidator<TaskItemDTO> validator)
        {
            _service = service;
            _validator = validator;

        }

        [HttpGet]
        [EnableRateLimiting("fixed")]
        public async Task<IActionResult> GetAll(
     [FromQuery] string? title,
     [FromQuery] DateTime? startDate,
     [FromQuery] DateTime? endDate,
     [FromQuery] bool? isCompleted,
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 10)
        {

            var result = await _service.GetAllAsync(title, startDate, endDate, isCompleted, pageNumber, pageSize);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskItemDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                var messages = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(RequestResponse<object>.Fail(string.Join("; ", messages), Error_Codes.ValidationError));
            }

            var result = await _service.CreateAsync(dto);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskItemDTO dto)
        {
            dto.Id = id;
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                var messages = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(RequestResponse<object>.Fail(string.Join("; ", messages), Error_Codes.ValidationError));
            }

            var result = await _service.UpdateAsync(id, dto);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return StatusCode((int)result.Code, result);
        }
    }
}
