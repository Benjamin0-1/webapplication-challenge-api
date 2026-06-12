using Api.Dtos;
using Api.Filters;
using Api.Mappers;
using Api.QueryExtensions;
using Api.Requests;
using Api.Services.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.Entities;
using Shared.Helpers;

namespace Api.Services;

public class ExecutiveService : IExecutiveService
{
    private readonly DatabaseContext _context;
    private readonly IValidator<CreateUserRequest> _createUserValidator;

    public ExecutiveService(DatabaseContext context, IValidator<CreateUserRequest> createUserValidator)
    {
        _context = context;
        _createUserValidator = createUserValidator;
    }

    public async Task<PaginatedDto<ClientDto>> GetAllClientsAsync(ClientFilter? filters,
        PaginationFilters pagination, CancellationToken cancellationToken)
    {
        IQueryable<Shared.Entities.UserEntity> query = _context.Users.AsQueryable();

        if (filters is not null)
            query = query.ApplyFilters(filters);

        int totalItems = await query.CountAsync(cancellationToken);

        var users = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedDto<ClientDto>
        {
            CurrentPage = pagination.Page,
            PageSize = pagination.PageSize,
            TotalItems = totalItems,
            Data = users.Select(ClientMapper.Map)
        };
    }

    public async Task<IEnumerable<ClientDto>> GetClientsByStatusAsync(bool isActive, CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .Where(u => u.IsActive == isActive)
            .ToListAsync(cancellationToken);

        return users.Select(ClientMapper.Map);
    }

    public async Task<ClientDto> CreateClientAsync(CreateUserRequest request, int executiveId, CancellationToken cancellationToken)
    {
        await _createUserValidator.ValidateAndThrowAsync(request, cancellationToken);

        var user = new UserEntity
        {
            FirstName    = request.FirstName,
            LastName     = request.LastName,
            Email        = request.Email,
            RFC          = request.RFC,
            Password     = PasswordHasher.Hash(request.Password),
            IsActive     = true,
            ExecutiveId  = executiveId,
            ClientTypeId = request.ClientTypeId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return ClientMapper.Map(user);
    }

    public async Task<ClientDto?> UpdateClientStatusAsync(int id, bool isActive, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null) return null;

        user.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);

        return ClientMapper.Map(user);
    }
}
