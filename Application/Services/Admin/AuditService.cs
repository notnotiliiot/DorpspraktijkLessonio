using Application.Dtos;

namespace Application.Services.Admin;

public class AuditService : IAuditService
{
    public Task<IReadOnlyCollection<AuditLogDto>> GetAuditLogsAsync()
    {
        // TODO: Replace with real data source
        var logs = new List<AuditLogDto>
        {
            new(DateTime.Now.AddMinutes(-30),"Admin","Created Lesson","Yoga Basics","Success"),
            new(DateTime.Now.AddMinutes(-20),"Trainer","Marked Attendance","Pilates Core","Success"),
            new(DateTime.Now.AddMinutes(-5),"Customer","Purchase Credits","Transaction","Failed")
        };
        return Task.FromResult<IReadOnlyCollection<AuditLogDto>>(logs);
    }
}
