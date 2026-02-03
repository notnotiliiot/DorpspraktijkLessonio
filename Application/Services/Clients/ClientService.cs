namespace Application.Services.Clients;

using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public Task<IReadOnlyCollection<ClientDto>> GetAllClientsAsync()
        => _clientRepository.GetAllAsync();

    public Task<ClientDto?> GetClientByIdAsync(Guid clientId)
        => _clientRepository.GetByIdAsync(clientId);

    public async Task RegisterClientAsync(
        string firstName,
        string lastName,
        string email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new BusinessRuleException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new BusinessRuleException("Last name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new BusinessRuleException("Email is required.");

        if (await _clientRepository.EmailExistsAsync(email))
            throw new BusinessRuleException("A client with this email already exists.");

        var client = new ClientDto(
            Guid.NewGuid(),
            firstName.Trim(),
            lastName.Trim(),
            email.Trim().ToLowerInvariant(),
            null, // PhoneNumber - optional
            DateTime.UtcNow // CreatedAt
        );

        await _clientRepository.AddAsync(client);
    }
}

