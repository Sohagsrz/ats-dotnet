using HireFlow.Common.DTOs.Admin;

namespace HireFlow.BLL.Repository.Admin;

public interface IAuditLogService
{
    Task LogAsync(string userId, string action, string entityName, string? entityId = null, string? details = null);
    Task<List<AuditLogDTO>> GetRecentAsync(int take = 100);
}
