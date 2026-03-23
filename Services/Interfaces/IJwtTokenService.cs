using OperationsTaskManagementApi.Entities;

namespace OperationsTaskManagementApi.Services.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}