namespace Application.Services.Clients;

using Application.Dtos;

public interface IClientService
{
    // Queries
    Task<IReadOnlyCollection<ClientDto>> GetAllClientsAsync();
    Task<ClientDto?> GetClientByIdAsync(Guid clientId);

    // Commands
    Task RegisterClientAsync(
        string firstName,
        string lastName,
        string email);
}