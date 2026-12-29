using HireFlow.Common.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace HireFlow.BLL.Repository.Storage
{
    public class FileStorageService : IFileStorageService
    {
        private readonly FileStorageSettings settings;

        public FileStorageService(FileStorageSettings settings)
        {
            this.settings = settings;
        }

        public string SaveFile(IFormFile file, string categoryKey, int candidateId)
        {
            var rule = this.settings.Categories[categoryKey];

            if (file.Length <= 0 || file.Length > rule.MaxSizeInBytes || !rule.IsExtensionAllowed(file.FileName))
                return string.Empty;

            var folderPath = Path.Combine(this.settings.BaseRootPath, rule.SubFolder);
            Directory.CreateDirectory(folderPath);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var timestamp = DateTime.UtcNow.ToString(this.settings.TimestampFormat);
            var fileName = $"{rule.FilePrefix}_{candidateId}_{timestamp}{ext}";
            var fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var relativeFolder = rule.SubFolder.Replace('\\', '/').Trim('/');
            return $"/{relativeFolder}/{fileName}";
        }

        public string UpdateFile(IFormFile file, string categoryKey, int candidateId)
        {
            this.DeleteCandidateFiles(categoryKey, candidateId);
            return this.SaveFile(file, categoryKey, candidateId);
        }

        public void DeleteCandidateFiles(string categoryKey, int candidateId)
        {
            var rule = this.settings.Categories[categoryKey];
            var folderPath = Path.Combine(this.settings.BaseRootPath, rule.SubFolder);

            if (!Directory.Exists(folderPath))
                return;

            var pattern = $"{rule.FilePrefix}_{candidateId}_*";
            var oldFiles = Directory.GetFiles(folderPath, pattern);

            foreach (var oldFile in oldFiles)
            {
                File.Delete(oldFile);
            }
        }

        public string GetPhysicalPath(string relativePath)
        {
            var trimmed = relativePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(this.settings.BaseRootPath, trimmed);
        }
    }
}
