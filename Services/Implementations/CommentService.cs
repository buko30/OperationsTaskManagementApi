using Microsoft.EntityFrameworkCore;
using OperationsTaskManagementApi.Data;
using OperationsTaskManagementApi.DTOs.Comments;
using OperationsTaskManagementApi.Entities;
using OperationsTaskManagementApi.Services.Interfaces;

namespace OperationsTaskManagementApi.Services.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;

        public CommentService(AppDbContext context)
        {
            _context = context;
        }

        public CommentResponseDto AddCommentToTask(int taskId, CreateCommentRequestDto request, int currentUserId)
        {
            var task = _context.TaskItems.FirstOrDefault(t => t.Id == taskId);

            if (task == null)
            {
                throw new Exception("Task was not found.");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == currentUserId);

            if (user == null)
            {
                throw new Exception("User was not found.");
            }

            var comment = new Comment
            {
                Content = request.Content,
                TaskItemId = taskId,
                UserId = currentUserId
            };

            _context.Comments.Add(comment);

            task.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            _context.Entry(comment).Reference(c => c.User).Load();

            return MapToCommentResponseDto(comment);
        }

        public List<CommentResponseDto> GetCommentsByTaskId(int taskId)
        {
            var taskExists = _context.TaskItems.Any(t => t.Id == taskId);

            if (!taskExists)
            {
                throw new Exception("Task was not found.");
            }

            var comments = _context.Comments
                .Include(c => c.User)
                .Where(c => c.TaskItemId == taskId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return comments.Select(MapToCommentResponseDto).ToList();
        }

        private static CommentResponseDto MapToCommentResponseDto(Comment comment)
        {
            return new CommentResponseDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                TaskItemId = comment.TaskItemId,
                UserId = comment.UserId,
                UserFullName = comment.User.FullName
            };
        }
    }
}