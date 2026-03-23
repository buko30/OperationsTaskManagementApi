using OperationsTaskManagementApi.DTOs.Auth;

namespace OperationsTaskManagementApi.Services.Interfaces
{
    public interface IAuthService
    {
        AuthResponseDto Register(RegisterRequestDto request);

        AuthResponseDto Login(LoginRequestDto request);
    }
}