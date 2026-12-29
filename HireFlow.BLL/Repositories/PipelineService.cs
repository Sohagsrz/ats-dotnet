using System.Text.RegularExpressions;
using HireFlow.Common.DTO.Pipeline;
using HireFlow.DAL.EF;
using HireFlow.DAL.Models;

namespace HireFlow.BLL.Repositories;

public class PipelineService : IPipelineService
{
    private readonly HireFlowDbContext dbContext;

    private static readonly Dictionary<int, string> KnownSkills = new()
    {
        { 1, "C#" }, { 2, ".NET" }, { 3, "SQL Server" }, { 4, "ASP.NET Core" },
        { 5, "JavaScript" }, { 6, "React" }, { 7, "Python" }, { 8, "Azure" }
    };

    public PipelineService(HireFlowDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public DashboardDTO GetDashboard()
    {
        var jobs = this.dbContext.JobPostings.ToList();
        var apps = this.dbContext.JobApplications.ToList();

        return new DashboardDTO
        {
            ActiveJobsCount = jobs.Count(j => j.Status == 1),
            NewApplicationsCount = apps.Count(a => a.Stage == 0),
            PendingScreeningCount = apps.Count(a => a.Stage == 1),
            ShortlistedCount = apps.Count(a => a.Stage == 2)
        };
    }

    public List<JobApplication> GetApplicantsForJob(
        int jobPostingId,
        string? skill = null,
        int? minExperience = null,
        int? stage = null,
        string? search = null)
    {
        var query = this.dbContext.JobApplications
            .Where(a => a.JobPostingId == jobPostingId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(skill))
            query = query.Where(a => a.Skills.Contains(skill) || a.ResumeText.Contains(skill));

        if (minExperience.HasValue)
            query = query.Where(a => a.ExperienceYears >= minExperience.Value);

        if (stage.HasValue)
            query = query.Where(a => a.Stage == stage.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.ApplicantName.Contains(search) || a.ApplicantEmail.Contains(search));

        return query.OrderByDescending(a => a.MatchPercentage).ToList();
    }

    public List<JobApplication> GetAllApplicants(int? jobId = null)
    {
        var query = this.dbContext.JobApplications.AsQueryable();
        if (jobId.HasValue)
            query = query.Where(a => a.JobPostingId == jobId.Value);

        return query.OrderByDescending(a => a.AppliedAt).ToList();
    }

    public JobApplication? GetApplicantById(int id)
    {
        return this.dbContext.JobApplications.FirstOrDefault(a => a.Id == id);
    }

    public void AddApplicant(JobApplication app)
    {
        app.Stage = 0;
        app.AppliedAt = DateTime.UtcNow;
        RunAIParseAndMatch(app);

        this.dbContext.JobApplications.Add(app);
        this.dbContext.SaveChanges();
    }

    public void UpdateStage(int id, int newStage, string? screeningNotes)
    {
        var app = this.dbContext.JobApplications.FirstOrDefault(a => a.Id == id);
        if (app == null)
            return;

        app.Stage = newStage;
        if (!string.IsNullOrWhiteSpace(screeningNotes))
            app.ScreeningNotes = screeningNotes;

        this.dbContext.SaveChanges();
    }

    public JobApplication? AnalyzeWithAI(int id)
    {
        var app = this.dbContext.JobApplications.FirstOrDefault(a => a.Id == id);
        if (app == null)
            return null;

        RunAIParseAndMatch(app);
        this.dbContext.SaveChanges();
        return app;
    }

    private void RunAIParseAndMatch(JobApplication app)
    {
        var text = app.ResumeText ?? string.Empty;

        var extracted = KnownSkills.Values
            .Where(s => text.Contains(s, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (extracted.Count > 0)
            app.Skills = string.Join(", ", extracted);

        var expMatch = Regex.Match(text, @"(\d+)\s*\+?\s*(years?|yrs?)", RegexOptions.IgnoreCase);
        if (expMatch.Success && int.TryParse(expMatch.Groups[1].Value, out int yrs) && app.ExperienceYears == 0)
            app.ExperienceYears = yrs;

        var requiredSkillIds = this.dbContext.JobRequiredSkills
            .Where(r => r.JobPostingId == app.JobPostingId)
            .Select(r => r.SkillId)
            .ToList();

        var requiredNames = requiredSkillIds
            .Where(id => KnownSkills.ContainsKey(id))
            .Select(id => KnownSkills[id])
            .ToList();

        if (requiredNames.Count > 0)
        {
            int matched = requiredNames.Count(req => text.Contains(req, StringComparison.OrdinalIgnoreCase));
            app.MatchPercentage = (int)Math.Round((double)matched / requiredNames.Count * 100);
        }
        else
        {
            app.MatchPercentage = extracted.Count > 0 ? 75 : 25;
        }
    }
}
