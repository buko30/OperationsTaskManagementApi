using OperationsTaskManagementApi.Entities.Enums;
using System.Xml.Linq;

namespace OperationsTaskManagementApi.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Open;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public int CreatedByUserId { get; set; }

        public int? AssignedToUserId { get; set; }

        public User CreatedByUser { get; set; } = null!;

        public User? AssignedToUser { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}