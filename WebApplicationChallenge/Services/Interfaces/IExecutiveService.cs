using Api.Dtos;
using Api.Filters;
using Api.Requests;

namespace Api.Services.Interfaces;

public interface IExecutiveService
{
    Task<PaginatedDto<ClientDto>> GetAllClientsAsync(ClientFilter? filters, PaginationFilters pagination, CancellationToken cancellationToken);
    Task<IEnumerable<ClientDto>> GetClientsByStatusAsync(bool isActive, CancellationToken cancellationToken);
    Task<ClientDto> CreateClientAsync(CreateUserRequest request, int executiveId, CancellationToken cancellationToken);
    Task<ClientDto?> UpdateClientStatusAsync(int id, bool isActive, CancellationToken cancellationToken);
}