using OperationsTaskManagementApi.Entities.Enums;

namespace OperationsTaskManagementApi.DTOs.Tasks
{
    public class TaskQueryParametersDto
    {
        public string? Search { get; set; }

        public TaskItemStatus? Status { get; set; }

        public TaskPriority? Priority { get; set; }

        private int _pageNumber = 1;
        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        private int _pageSize = 5;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1 ? 5 : value > 50 ? 50 : value;
        }
    }
}