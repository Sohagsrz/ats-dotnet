using Microsoft.AspNetCore.Http;

namespace HireFlow.BLL.Repository.Storage
{
    public interface IFileStorageService
    {
        string SaveFile(IFormFile file, string categoryKey, int candidateId);
        string UpdateFile(IFormFile file, string categoryKey, int candidateId);
        void DeleteCandidateFiles(string categoryKey, int candidateId);
        string GetPhysicalPath(string relativePath);
    }
}
