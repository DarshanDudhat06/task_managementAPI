using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using task_managementAPI.Dtos;
using task_managementAPI.Services.InterFace;

namespace task_managementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _service;

        public TaskController(ITaskService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(string? status,  int page = 1, int pageSize = 10)
        {
            var tasks = await _service.GetAllAsync(status, page, pageSize);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _service.GetByIdAsync(id);
            if (task == null) return NotFound(new { message = "Task not found" });

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskDto dto)
        {
            try
            {
                var task = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);
                if (!updated) return NotFound(new { message = "Task not found" });

                return Ok(new { message = "Task updated successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { message = "Task not found" });

            return Ok(new { message = "Task deleted successfully" });
        }
    }
}
