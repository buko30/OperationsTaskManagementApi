using OperationsTaskManagementApi.DTOs.Users;

namespace OperationsTaskManagementApi.Services.Interfaces
{
    public interface IUserService
    {
        List<UserResponseDto> GetAllUsers();
    }
}