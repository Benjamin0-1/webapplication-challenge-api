using Api.Dtos;
using Api.Requests;

namespace Api.Services.Interfaces;

public interface ILoginService
{
    Task<JwtDto?> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken);
}
