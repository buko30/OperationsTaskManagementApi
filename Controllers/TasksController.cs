using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsTaskManagementApi.DTOs.Tasks;
using OperationsTaskManagementApi.Services.Interfaces;
using System.Security.Claims;

namespace OperationsTaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public IActionResult CreateTask(CreateTaskRequestDto request)
        {
            var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserIdClaim))
            {
                return Unauthorized("User ID claim not found.");
            }

            var currentUserId = int.Parse(currentUserIdClaim);

            var createdTask = _taskService.CreateTask(request, currentUserId);

            return Ok(createdTask);
        }

        [HttpGet]
        public IActionResult GetAllTasks([FromQuery] TaskQueryParametersDto queryParameters)
        {
            var tasks = _taskService.GetAllTasks(queryParameters);

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _taskService.GetTaskById(id);

            return Ok(task);
        }

        [HttpPut("{id}/assign")]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult AssignTask(int id, AssignTaskRequestDto request)
        {
            var updatedTask = _taskService.AssignTask(id, request);

            return Ok(updatedTask);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateTaskStatus(int id, UpdateTaskStatusRequestDto request)
        {
            var updatedTask = _taskService.UpdateTaskStatus(id, request);

            return Ok(updatedTask);
        }

        [HttpPut("{id}/priority")]
        [Authorize(Roles = "Manager,Admin")]
        public IActionResult UpdateTaskPriority(int id, UpdateTaskPriorityRequestDto request)
        {
            var updatedTask = _taskService.UpdateTaskPriority(id, request);

            return Ok(updatedTask);
        }
    }
}