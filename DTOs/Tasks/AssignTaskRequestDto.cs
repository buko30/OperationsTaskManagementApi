using System.ComponentModel.DataAnnotations;

namespace OperationsTaskManagementApi.DTOs.Tasks
{
    public class AssignTaskRequestDto
    {
        [Required]
        public int AssignedToUserId { get; set; }
    }
}