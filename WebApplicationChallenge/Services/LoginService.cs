using Api.Dtos;
using Api.Helpers;
using Api.Requests;
using Api.Services.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.Helpers;

namespace Api.Services;

public class LoginService : ILoginService
{
    private readonly DatabaseContext _context;
    private readonly IValidator<UserLoginRequest> _validator;

    public LoginService(DatabaseContext context, IValidator<UserLoginRequest> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<JwtDto?> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await _context.Executives
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user is null || !PasswordHasher.Verify(request.Password, user.Password))
        {
            return null;
        }

        return JwtService.CreateToken(user);
    }
}
