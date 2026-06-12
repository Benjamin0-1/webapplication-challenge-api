using Api.Requests;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Api.Validators;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator(DatabaseContext db)
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();

        // un ejecutivo no se puede registrar a si mismo como "usuario normal" .
        RuleFor(x => x.RFC)
            .NotEmpty()
            .Length(12, 13)
            .MustAsync(async (rfc, ct) =>
            {
                var existsInUsers      = await db.Users.AnyAsync(u => u.RFC == rfc, ct);
                var existsInExecutives = await db.Executives.AnyAsync(e => e.RFC == rfc, ct);
                return !existsInUsers && !existsInExecutives;
            })
            .WithMessage("RFC already exists in the system.");

        // lo mismo para email.
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MustAsync(async (email, ct) =>
            {
                var existsInUsers      = await db.Users.AnyAsync(u => u.Email == email, ct);
                var existsInExecutives = await db.Executives.AnyAsync(e => e.Email == email, ct);
                return !existsInUsers && !existsInExecutives;
            })
            .WithMessage("Email already exists in the system.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");
    }
}
