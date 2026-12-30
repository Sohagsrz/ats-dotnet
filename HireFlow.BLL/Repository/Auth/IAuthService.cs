using HireFlow.Common.DTOs.Auth;

namespace HireFlow.BLL.Repository.Auth;

public interface IAuthService
{
    AuthResponseDTO Login(LoginRequestDTO request);
    AuthResponseDTO Register(RegisterRequestDTO request);
}
