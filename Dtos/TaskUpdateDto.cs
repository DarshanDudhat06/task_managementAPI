using System.ComponentModel.DataAnnotations;

namespace task_managementAPI.Dtos
{
    public class TaskUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string Status { get; set; } = "New";

        public DateTime? DueDate { get; set; }
    }
}
