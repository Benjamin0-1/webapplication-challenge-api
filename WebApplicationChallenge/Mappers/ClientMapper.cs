using Api.Dtos;
using Shared.Entities;

namespace Api.Mappers;

public static class ClientMapper
{
    public static readonly Func<UserEntity, ClientDto> Map = entity => new ClientDto
    {
        Id = entity.Id,
        FirstName = entity.FirstName,
        LastName = entity.LastName,
        Email = entity.Email,
        RFC = entity.RFC,
        CreatedAt = entity.CreatedAt,
        IsActive = entity.IsActive,
        ExecutiveId = entity.ExecutiveId,
        ClientTypeId = entity.ClientTypeId.GetValueOrDefault()
    };
}
