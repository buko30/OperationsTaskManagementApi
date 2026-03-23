using OperationsTaskManagementApi.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace OperationsTaskManagementApi.DTOs.Tasks
{
    public class UpdateTaskPriorityRequestDto
    {
        [Required]
        public TaskPriority Priority { get; set; }
    }
}