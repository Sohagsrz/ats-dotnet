using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HireFlow.Common.Configuration
{
    public class FileStorageSettings
    {
        public string BaseRootPath { get; set; } = string.Empty;
        public string TimestampFormat { get; set; } = "yyyyMMdd_HHmmss";
        public Dictionary<string, FileCategorySettings> Categories { get; set; } = new Dictionary<string, FileCategorySettings>();
    }

    public class FileCategorySettings
    {
        public string SubFolder { get; set; } = string.Empty;
        public string FilePrefix { get; set; } = string.Empty;
        public int MaxSizeInMb { get; set; }
        public List<string> AllowedExtensions { get; set; } = new List<string>();

        public long MaxSizeInBytes => this.MaxSizeInMb * 1024L * 1024L;

        public bool IsExtensionAllowed(string? fileName)
        {
            var ext = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(ext))
                return false;

            return this.AllowedExtensions.Any(x =>
                string.Equals(x, ext, StringComparison.OrdinalIgnoreCase));
        }
    }
}
