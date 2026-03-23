using OperationsTaskManagementApi.Data;
using OperationsTaskManagementApi.DTOs.Users;
using OperationsTaskManagementApi.Services.Interfaces;

namespace OperationsTaskManagementApi.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public List<UserResponseDto> GetAllUsers()
        {
            var users = _context.Users.ToList();

            return users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            }).ToList();
        }
    }
}