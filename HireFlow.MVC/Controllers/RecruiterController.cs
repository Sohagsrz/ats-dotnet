using System.Text;
using HireFlow.Common.DTO.JobPosting;
using HireFlow.Common.DTO.Pipeline;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HireFlow.MVC.Controllers;

public class RecruiterController : Controller
{
    private readonly Uri baseAddress = new("http://localhost:5174/api/");
    private readonly HttpClient _httpClient;

    public RecruiterController(HttpClient httpClient)
    {
        this._httpClient = httpClient;
        this._httpClient.BaseAddress = baseAddress;
    }

    public IActionResult Dashboard()
    {
        var model = new DashboardDTO();
        var response = this._httpClient.GetAsync("Pipeline/dashboard").Result;
        if (response.IsSuccessStatusCode)
        {
            var data = response.Content.ReadAsStringAsync().Result;
            model = JsonConvert.DeserializeObject<DashboardDTO>(data) ?? new DashboardDTO();
        }

        var jobsResp = this._httpClient.GetAsync("JobPosting").Result;
        var jobs = jobsResp.IsSuccessStatusCode
            ? JsonConvert.DeserializeObject<List<JobPostingDTO>>(jobsResp.Content.ReadAsStringAsync().Result) ?? new()
            : new List<JobPostingDTO>();

        ViewBag.RecentJobs = jobs.Take(5).ToList();
        return View(model);
    }

    public IActionResult Jobs(JobStatus? status = null, string? search = null)
    {
        var query = new List<string>();
        if (status.HasValue) query.Add($"status={(int)status.Value}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        var url = "JobPosting" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

        var jobs = new List<JobPostingDTO>();
        var response = this._httpClient.GetAsync(url).Result;
        if (response.IsSuccessStatusCode)
        {
            var data = response.Content.ReadAsStringAsync().Result;
            jobs = JsonConvert.DeserializeObject<List<JobPostingDTO>>(data) ?? new();
        }

        ViewBag.SelectedStatus = status;
        ViewBag.Search = search;
        return View(jobs);
    }

    public IActionResult JobDetails(int id)
    {
        var response = this._httpClient.GetAsync($"JobPosting/{id}").Result;
        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Jobs));

        var data = response.Content.ReadAsStringAsync().Result;
        var job = JsonConvert.DeserializeObject<JobPostingDTO>(data);
        return View(job);
    }

    [HttpGet]
    public IActionResult CreateJob()
    {
        return View(new CreateJobPosting
        {
            DepartmentId = 1,
            RecruiterId = 1,
            HiringManagerId = 2,
            Deadline = DateTime.Today.AddDays(30),
            Status = JobStatus.Active
        });
    }

    [HttpPost]
    public IActionResult CreateJob(CreateJobPosting dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
        var response = this._httpClient.PostAsync("JobPosting", content).Result;

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Job posting created!";
            return RedirectToAction(nameof(Jobs));
        }

        TempData["Error"] = "Failed to create job posting.";
        return View(dto);
    }

    [HttpGet]
    public IActionResult EditJob(int id)
    {
        var response = this._httpClient.GetAsync($"JobPosting/{id}").Result;
        if (!response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Jobs));

        var job = JsonConvert.DeserializeObject<JobPostingDTO>(response.Content.ReadAsStringAsync().Result)!;
        var model = new UpdateJobPosting
        {
            Title = job.Title,
            Description = job.Description,
            Requirements = job.Requirements,
            DepartmentId = job.DepartmentId,
            HiringManagerId = job.HiringManagerId,
            SalaryMin = job.SalaryMin,
            SalaryMax = job.SalaryMax,
            Location = job.Location,
            JobType = job.JobType,
            Deadline = job.Deadline,
            Status = job.Status,
            RequiredSkillIds = job.RequiredSkillIds
        };
        ViewBag.JobId = id;
        return View(model);
    }

    [HttpPost]
    public IActionResult EditJob(int id, UpdateJobPosting dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.JobId = id;
            return View(dto);
        }

        var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
        var response = this._httpClient.PutAsync($"JobPosting/{id}", content).Result;

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Job posting updated!";
            return RedirectToAction(nameof(Jobs));
        }

        TempData["Error"] = "Failed to update job posting.";
        ViewBag.JobId = id;
        return View(dto);
    }

    public IActionResult CloseJob(int id)
    {
        this._httpClient.PatchAsync($"JobPosting/{id}/close", null).Wait();
        TempData["Success"] = "Job closed.";
        return RedirectToAction(nameof(Jobs));
    }

    public IActionResult ArchiveJob(int id)
    {
        this._httpClient.PatchAsync($"JobPosting/{id}/archive", null).Wait();
        TempData["Success"] = "Job archived.";
        return RedirectToAction(nameof(Jobs));
    }

    public IActionResult DeleteJob(int id)
    {
        this._httpClient.DeleteAsync($"JobPosting/{id}").Wait();
        TempData["Success"] = "Job deleted.";
        return RedirectToAction(nameof(Jobs));
    }

    public IActionResult Applicants(int id, string? skill = null, int? minExperience = null, ApplicationStage? stage = null, string? search = null)
    {
        var jobResp = this._httpClient.GetAsync($"JobPosting/{id}").Result;
        if (!jobResp.IsSuccessStatusCode)
            return RedirectToAction(nameof(Jobs));

        var job = JsonConvert.DeserializeObject<JobPostingDTO>(jobResp.Content.ReadAsStringAsync().Result);

        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(skill)) query.Add($"skill={Uri.EscapeDataString(skill)}");
        if (minExperience.HasValue) query.Add($"minExperience={minExperience.Value}");
        if (stage.HasValue) query.Add($"stage={(int)stage.Value}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");

        var url = $"Pipeline/job/{id}/applicants" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        var appsResp = this._httpClient.GetAsync(url).Result;
        var applicants = appsResp.IsSuccessStatusCode
            ? JsonConvert.DeserializeObject<List<ApplicantDTO>>(appsResp.Content.ReadAsStringAsync().Result) ?? new()
            : new List<ApplicantDTO>();

        ViewBag.Job = job;
        ViewBag.Skill = skill;
        ViewBag.MinExperience = minExperience;
        ViewBag.Stage = stage;
        ViewBag.Search = search;
        return View(applicants);
    }

    public IActionResult Pipeline(int? jobId = null)
    {
        var jobsResp = this._httpClient.GetAsync("JobPosting").Result;
        var jobs = jobsResp.IsSuccessStatusCode
            ? JsonConvert.DeserializeObject<List<JobPostingDTO>>(jobsResp.Content.ReadAsStringAsync().Result) ?? new()
            : new List<JobPostingDTO>();

        var url = jobId.HasValue ? $"Pipeline/applicants?jobId={jobId.Value}" : "Pipeline/applicants";
        var appsResp = this._httpClient.GetAsync(url).Result;
        var applicants = appsResp.IsSuccessStatusCode
            ? JsonConvert.DeserializeObject<List<ApplicantDTO>>(appsResp.Content.ReadAsStringAsync().Result) ?? new()
            : new List<ApplicantDTO>();

        ViewBag.Jobs = jobs;
        ViewBag.SelectedJobId = jobId;
        return View(applicants);
    }

    [HttpPost]
    public IActionResult UpdateStage(int applicationId, ApplicationStage newStage, string? screeningNotes, int? jobId, string returnTo = "Pipeline")
    {
        var dto = new UpdateStageDTO { NewStage = newStage, ScreeningNotes = screeningNotes ?? string.Empty };
        var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
        this._httpClient.PutAsync($"Pipeline/applicants/{applicationId}/stage", content).Wait();
        TempData["Success"] = $"Candidate moved to {newStage}.";

        if (returnTo == "Applicants" && jobId.HasValue)
            return RedirectToAction(nameof(Applicants), new { id = jobId.Value });

        return RedirectToAction(nameof(Pipeline), new { jobId });
    }

    [HttpPost]
    public IActionResult AnalyzeAI(int applicationId, int jobId)
    {
        this._httpClient.PostAsync($"Pipeline/applicants/{applicationId}/ai-analyze", null).Wait();
        TempData["Success"] = "AI Resume Parsing & Match % updated!";
        return RedirectToAction(nameof(Applicants), new { id = jobId });
    }

    [HttpPost]
    public IActionResult SubmitApplicant(CreateApplicant dto)
    {
        var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
        this._httpClient.PostAsync("Pipeline/applicants", content).Wait();
        TempData["Success"] = "Applicant added & AI-scored!";
        return RedirectToAction(nameof(Applicants), new { id = dto.JobPostingId });
    }

    public IActionResult DownloadResume(int id)
    {
        var response = this._httpClient.GetAsync($"Pipeline/applicants/{id}/resume").Result;
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var bytes = response.Content.ReadAsByteArrayAsync().Result;
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? $"resume_{id}.txt";
        return File(bytes, "text/plain", fileName);
    }
}
