using OperationsTaskManagementApi.Data;
using OperationsTaskManagementApi.DTOs.Auth;
using OperationsTaskManagementApi.Entities;
using OperationsTaskManagementApi.Services.Interfaces;

namespace OperationsTaskManagementApi.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasherService _passwordHasherService;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(
            AppDbContext context,
            IPasswordHasherService passwordHasherService,
            IJwtTokenService jwtTokenService)
        {
            _context = context;
            _passwordHasherService = passwordHasherService;
            _jwtTokenService = jwtTokenService;
        }

        public AuthResponseDto Register(RegisterRequestDto request)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == request.Email);

            if (existingUser != null)
            {
                throw new Exception("A user with this email already exists.");
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = _passwordHasherService.HashPassword(request.Password),
                Role = request.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        public AuthResponseDto Login(LoginRequestDto request)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
            {
                throw new Exception("Invalid email or password.");
            }

            var isPasswordValid = _passwordHasherService.VerifyPassword(request.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new Exception("Invalid email or password.");
            }

            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }
    }
}