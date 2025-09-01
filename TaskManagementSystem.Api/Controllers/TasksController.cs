using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;

        public TasksController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks([FromQuery] bool? isCompleted, [FromQuery] DateTime? dueDate)
        {
            var tasks = await _taskRepository.GetAllAsync(isCompleted, dueDate);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createTaskDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var task = new Task
            {
                Id = Guid.NewGuid(),
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                DueDate = createTaskDto.DueDate,
                IsCompleted = false,
                CreatedDate = DateTime.UtcNow
            };

            var taskId = await _taskRepository.AddAsync(task);
            return CreatedAtAction(nameof(GetTaskById), new { id = taskId }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskDto updateTaskDto)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
            {
                return NotFound();
            }

            if (updateTaskDto.Title != null)
            {
                existingTask.Title = updateTaskDto.Title;
            }
            if (updateTaskDto.Description != null)
            {
                existingTask.Description = updateTaskDto.Description;
            }
            if (updateTaskDto.IsCompleted.HasValue)
            {
                existingTask.IsCompleted = updateTaskDto.IsCompleted.Value;
            }
            if (updateTaskDto.DueDate.HasValue)
            {
                existingTask.DueDate = updateTaskDto.DueDate.Value;
            }

            await _taskRepository.UpdateAsync(existingTask);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
            {
                return NotFound();
            }

            await _taskRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}