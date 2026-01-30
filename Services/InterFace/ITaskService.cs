using task_managementAPI.Dtos;
using task_managementAPI.Model;

namespace task_managementAPI.Services.InterFace
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllAsync(string? status, int page, int pageSize);
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskDto dto);
        Task<bool> UpdateAsync(int id, TaskUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
