using Application.DTOs.AuthDTOs;
using Application.Responses;

namespace Application.InterfacesService;

public interface IAuthService
{
    Task<AppiResponse<string>> RegisterAsync(RegisterDTO register);

    Task<AppiResponse<string>> LoginAsync(LoginDTO login);
}
