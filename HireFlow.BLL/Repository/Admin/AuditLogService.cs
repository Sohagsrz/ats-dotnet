using HireFlow.Common.DTOs.Admin;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Repository.Admin;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _db;

    public AuditLogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(string userId, string action, string entityName, string? entityId = null, string? details = null)
    {
        var entry = new AuditLog
        {
            UserId = string.IsNullOrWhiteSpace(userId) ? "system" : userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            Timestamp = DateTime.UtcNow
        };

        _db.AuditLogs.Add(entry);
        await _db.SaveChangesAsync();
    }

    public async Task<List<AuditLogDTO>> GetRecentAsync(int take = 100)
    {
        var count = Math.Clamp(take, 1, 500);
        return await _db.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.Timestamp)
            .Take(count)
            .Select(a => new AuditLogDTO
            {
                Id = a.Id,
                UserId = a.UserId,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                Details = a.Details,
                Timestamp = a.Timestamp
            })
            .ToListAsync();
    }
}
