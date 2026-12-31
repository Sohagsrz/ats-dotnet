using System;
using System.IO;
using System.Text;
using UglyToad.PdfPig;

namespace HireFlow.Common.Utilities
{
    public static class CVTextExtractor
    {
        private const int MaxExtractedCharacters = 12000;

        public static string ExtractText(Stream pdfStream)
        {
            if (pdfStream == null || !pdfStream.CanRead)
                return string.Empty;

            using var memoryStream = new MemoryStream();
            pdfStream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            using var document = PdfDocument.Open(memoryStream);
            return ReadPages(document);
        }

        public static string ExtractText(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return string.Empty;

            using var document = PdfDocument.Open(filePath);
            return ReadPages(document);
        }

        private static string ReadPages(PdfDocument document)
        {
            var sb = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                if (!string.IsNullOrWhiteSpace(page.Text))
                {
                    sb.AppendLine(page.Text);
                }
            }

            var words = sb.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var cleaned = string.Join(" ", words);

            if (cleaned.Length > MaxExtractedCharacters)
            {
                return cleaned.Substring(0, MaxExtractedCharacters);
            }

            return cleaned;
        }
    }
}
