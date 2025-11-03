using TodoApp.Application.DTOs.Responses;

namespace TodoApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> ValidateUserAndGenerateTokenAsync(string username, string password);

    }
}
