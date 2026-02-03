using Application.Dtos;

namespace Application.Abstractions;

public interface IClientRepository
{
    Task<IReadOnlyCollection<ClientDto>> GetAllAsync();
    Task<ClientDto?> GetByIdAsync(Guid clientId);
    Task AddAsync(ClientDto client);
    Task<bool> EmailExistsAsync(string email);
}
