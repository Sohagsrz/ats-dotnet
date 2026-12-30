using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs.Admin;

public class DepartmentDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DepartmentUpsertDTO
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}

public class SkillDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SkillUpsertDTO
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Category { get; set; } = string.Empty;
}

public class AuditLogDTO
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; }
}

public class AuditLogCreateDTO
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Action { get; set; } = string.Empty;

    [Required]
    public string EntityName { get; set; } = string.Empty;

    public string? EntityId { get; set; }
    public string? Details { get; set; }
}

public class PipelineStageCountDTO
{
    public string Stage { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class AdminAnalyticsDTO
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalJobs { get; set; }
    public int OpenJobs { get; set; }
    public int TotalApplications { get; set; }
    public int ShortlistedCount { get; set; }
    public int HiredCount { get; set; }
    public double ShortlistRate { get; set; }
    public List<PipelineStageCountDTO> PipelineFunnel { get; set; } = new();
}

public class AIRequestDTO
{
    [Required]
    public string Prompt { get; set; } = string.Empty;

    public string? SystemInstruction { get; set; }
}

public class AIResponseDTO
{
    public bool Success { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Provider { get; set; } = "Gemini";
    public string? Error { get; set; }
}

public class SystemSettingDTO
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class SystemSettingUpsertDTO
{
    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Value { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }
}
