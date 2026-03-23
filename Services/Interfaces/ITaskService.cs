using OperationsTaskManagementApi.DTOs.Tasks;
using OperationsTaskManagementApi.Helpers;

namespace OperationsTaskManagementApi.Services.Interfaces
{
    public interface ITaskService
    {
        TaskResponseDto CreateTask(CreateTaskRequestDto request, int currentUserId);

        PagedResult<TaskResponseDto> GetAllTasks(TaskQueryParametersDto queryParameters);

        TaskResponseDto GetTaskById(int id);

        TaskResponseDto AssignTask(int taskId, AssignTaskRequestDto request);

        TaskResponseDto UpdateTaskStatus(int taskId, UpdateTaskStatusRequestDto request);

        TaskResponseDto UpdateTaskPriority(int taskId, UpdateTaskPriorityRequestDto request);
    }
}