using OperationsTaskManagementApi.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace OperationsTaskManagementApi.DTOs.Tasks
{
    public class UpdateTaskStatusRequestDto
    {
        [Required]
        public TaskItemStatus Status { get; set; }
    }
}