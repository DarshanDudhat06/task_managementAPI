using Microsoft.EntityFrameworkCore;
using task_managementAPI.Dtos;
using task_managementAPI.Model;
using task_managementAPI.Model.Data;
using task_managementAPI.Services.InterFace;
using task_managementAPI.Validation;

namespace task_managementAPI.Services
{
    public class TaskServices : ITaskService
    {
        private readonly TaskDbContext _context;

        public TaskServices(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllAsync(string? status, int page, int pageSize)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.Status == status);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TaskItem> CreateAsync(TaskDto dto)
        {
            if (!TaskValidation.IsValidStatus(dto.Status))
                throw new ArgumentException("Invalid status...");

            if (!TaskValidation.IsDueDateValid(dto.DueDate))
                throw new ArgumentException("Due date cannot be in the past");

            var taskItem = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                DueDate = dto.DueDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(taskItem);
            await _context.SaveChangesAsync();
            return taskItem;
        }

        public async Task<bool> UpdateAsync(int id, TaskUpdateDto dto)
        {
            var taskItem = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id);
            if (taskItem == null) return false;

            if (!TaskValidation.IsValidStatus(dto.Status))
                throw new ArgumentException("Invalid status. Allowed: New, InProgress, Completed");

            if (!TaskValidation.IsDueDateValid(dto.DueDate))
                throw new ArgumentException("Due date cannot be in the past");

            taskItem.Title = dto.Title;
            taskItem.Description = dto.Description;
            taskItem.Status = dto.Status;
            taskItem.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var taskItem = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id);
            if (taskItem == null) return false;

            _context.Tasks.Remove(taskItem);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
