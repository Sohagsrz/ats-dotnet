using HireFlow.Common.DTOs.Admin;

namespace HireFlow.BLL.Repository.Admin;

public interface IAuditLogService
{
    void Log(string userId, string action, string entityName, string? entityId = null, string? details = null);
    List<AuditLogDTO> GetRecent(int take = 100);
}
