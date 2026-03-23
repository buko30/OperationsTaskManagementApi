using OperationsTaskManagementApi.DTOs.Comments;

namespace OperationsTaskManagementApi.Services.Interfaces
{
    public interface ICommentService
    {
        CommentResponseDto AddCommentToTask(int taskId, CreateCommentRequestDto request, int currentUserId);

        List<CommentResponseDto> GetCommentsByTaskId(int taskId);
    }
}