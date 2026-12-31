using HireFlow.Common.DTOs.Auth;

namespace HireFlow.BLL.Repository.Auth;

public interface IAuthService
{
    Task<(bool Success, AuthResponseDTO? Response, string? Error)> LoginAsync(LoginRequestDTO request);
    Task<(bool Success, AuthResponseDTO? Response, string? Error)> RegisterAsync(RegisterRequestDTO request);
}
