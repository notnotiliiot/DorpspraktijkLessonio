using Application.Dtos;

namespace Application.Services.Admin;

public interface IAuditService
{
    Task<IReadOnlyCollection<AuditLogDto>> GetAuditLogsAsync();
}
