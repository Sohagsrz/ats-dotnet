namespace HireFlow.BLL.Services;

public class ResumeStorage(string directory)
{
    public async Task<string> Save(Stream input, string? filename)
    {
        string extension = Path.GetExtension(filename)?.ToLowerInvariant() ?? "";
        if (extension != ".pdf" && extension != ".docx")
            throw new ArgumentException("Upload a PDF or DOCX file.");

        Directory.CreateDirectory(directory);
        string name = Guid.NewGuid().ToString("N") + extension;
        string path = Path.Combine(directory, name);
        try
        {
            using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            byte[] buffer = new byte[81920];
            int count;
            while ((count = await input.ReadAsync(buffer)) > 0)
            {
                if (output.Length + count > 5 * 1024 * 1024)
                    throw new ArgumentException("Your CV must be 5 MB or smaller.");
                await output.WriteAsync(buffer.AsMemory(0, count));
            }
            if (output.Length == 0) throw new ArgumentException("Your CV file is empty.");
        }
        catch
        {
            File.Delete(path);
            throw;
        }
        return name;
    }

    public void Remove(string name)
    {
        if (!string.IsNullOrEmpty(name) && Path.GetFileName(name) == name)
            File.Delete(Path.Combine(directory, name));
    }
}
