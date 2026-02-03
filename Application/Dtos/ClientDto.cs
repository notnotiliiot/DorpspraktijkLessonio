namespace Application.Dtos;

public record ClientDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email
);
