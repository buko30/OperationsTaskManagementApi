using Microsoft.EntityFrameworkCore;
using OperationsTaskManagementApi.Data;
using OperationsTaskManagementApi.DTOs.Tasks;
using OperationsTaskManagementApi.Entities;
using OperationsTaskManagementApi.Entities.Enums;
using OperationsTaskManagementApi.Helpers;
using OperationsTaskManagementApi.Services.Interfaces;

namespace OperationsTaskManagementApi.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public TaskResponseDto CreateTask(CreateTaskRequestDto request, int currentUserId)
        {
            var creator = _context.Users.FirstOrDefault(u => u.Id == currentUserId);

            if (creator == null)
            {
                throw new Exception("Creator user was not found.");
            }

            var taskItem = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = TaskItemStatus.Open,
                CreatedByUserId = currentUserId
            };

            _context.TaskItems.Add(taskItem);
            _context.SaveChanges();

            _context.Entry(taskItem).Reference(t => t.CreatedByUser).Load();

            return MapToTaskResponseDto(taskItem);
        }

        public PagedResult<TaskResponseDto> GetAllTasks(TaskQueryParametersDto queryParameters)
        {
            var query = _context.TaskItems
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParameters.Search))
            {
                query = query.Where(t =>
                    t.Title.Contains(queryParameters.Search) ||
                    t.Description.Contains(queryParameters.Search));
            }

            if (queryParameters.Status.HasValue)
            {
                query = query.Where(t => t.Status == queryParameters.Status.Value);
            }

            if (queryParameters.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == queryParameters.Priority.Value);
            }

            var totalCount = query.Count();

            var tasks = query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                .Take(queryParameters.PageSize)
                .ToList();

            return new PagedResult<TaskResponseDto>
            {
                Items = tasks.Select(MapToTaskResponseDto).ToList(),
                PageNumber = queryParameters.PageNumber,
                PageSize = queryParameters.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)queryParameters.PageSize)
            };
        }

        public TaskResponseDto GetTaskById(int id)
        {
            var task = _context.TaskItems
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                throw new Exception("Task was not found.");
            }

            return MapToTaskResponseDto(task);
        }

        public TaskResponseDto AssignTask(int taskId, AssignTaskRequestDto request)
        {
            var task = _context.TaskItems
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefault(t => t.Id == taskId);

            if (task == null)
            {
                throw new Exception("Task was not found.");
            }

            var assignedUser = _context.Users.FirstOrDefault(u => u.Id == request.AssignedToUserId);

            if (assignedUser == null)
            {
                throw new Exception("Assigned user was not found.");
            }

            task.AssignedToUserId = request.AssignedToUserId;
            task.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            _context.Entry(task).Reference(t => t.AssignedToUser).Load();

            return MapToTaskResponseDto(task);
        }

        public TaskResponseDto UpdateTaskStatus(int taskId, UpdateTaskStatusRequestDto request)
        {
            var task = _context.TaskItems
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefault(t => t.Id == taskId);

            if (task == null)
            {
                throw new Exception("Task was not found.");
            }

            task.Status = request.Status;
            task.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            return MapToTaskResponseDto(task);
        }

        public TaskResponseDto UpdateTaskPriority(int taskId, UpdateTaskPriorityRequestDto request)
        {
            var task = _context.TaskItems
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefault(t => t.Id == taskId);

            if (task == null)
            {
                throw new Exception("Task was not found.");
            }

            task.Priority = request.Priority;
            task.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            return MapToTaskResponseDto(task);
        }

        private static TaskResponseDto MapToTaskResponseDto(TaskItem task)
        {
            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                CreatedByUserId = task.CreatedByUserId,
                CreatedByUserName = task.CreatedByUser.FullName,
                AssignedToUserId = task.AssignedToUserId,
                AssignedToUserName = task.AssignedToUser?.FullName
            };
        }
    }
}