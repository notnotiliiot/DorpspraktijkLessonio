namespace Infrastructure.Repositories.Clients;


using Microsoft.EntityFrameworkCore;
using Application.Abstractions;
using Application.Dtos;
using Infrastructure.Persistence;
using DorpspraktijkLessonio.Domain.Entities;

public class ClientRepository : IClientRepository
{
    private readonly LessonioDbContext _context;

    public ClientRepository(LessonioDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ClientDto>> GetAllAsync()
    {
        return await _context.Clients
            .Select(c => new ClientDto(
                c.Id,
                c.FirstName,
                c.LastName,
                c.Email,
                c.PhoneNumber,
                c.CreatedAt))
            .ToListAsync();
    }

    public async Task<ClientDto?> GetByIdAsync(Guid clientId)
    {
        return await _context.Clients
            .Where(c => c.Id == clientId)
            .Select(c => new ClientDto(
                c.Id,
                c.FirstName,
                c.LastName,
                c.Email,
                c.PhoneNumber,
                c.CreatedAt))
            .SingleOrDefaultAsync();
    }

    public Task<bool> EmailExistsAsync(string email)
        => _context.Clients.AnyAsync(c => c.Email == email);

    public async Task AddAsync(ClientDto client)
    {
        _context.Clients.Add(new Client
        {
            Id = client.Id,
            FirstName = client.FirstName,
            LastName = client.LastName,
            Email = client.Email,
            PhoneNumber = client.PhoneNumber,
            CreatedAt = client.CreatedAt
        });

        await _context.SaveChangesAsync();
    }
}
