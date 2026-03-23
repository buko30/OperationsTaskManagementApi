using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsTaskManagementApi.DTOs.Comments;
using OperationsTaskManagementApi.Services.Interfaces;
using System.Security.Claims;

namespace OperationsTaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/tasks/{taskId}/comments")]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public IActionResult AddComment(int taskId, CreateCommentRequestDto request)
        {
            var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserIdClaim))
            {
                return Unauthorized("User ID claim not found.");
            }

            var currentUserId = int.Parse(currentUserIdClaim);

            var comment = _commentService.AddCommentToTask(taskId, request, currentUserId);

            return Ok(comment);
        }

        [HttpGet]
        public IActionResult GetComments(int taskId)
        {
            var comments = _commentService.GetCommentsByTaskId(taskId);

            return Ok(comments);
        }
    }
}