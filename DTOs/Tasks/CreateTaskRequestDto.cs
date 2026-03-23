using OperationsTaskManagementApi.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace OperationsTaskManagementApi.DTOs.Tasks
{
    public class CreateTaskRequestDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    }
}