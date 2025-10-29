namespace EntropyHarvester.Code.IO;

public class SaveFile(FileInfo file)
{
    public FileInfo File { get; set; } = file;
    public string SaveName => Path.GetFileNameWithoutExtension(File.FullName);
    public DateTime CreationTime { get; set; } = file.LastWriteTime;
    public TimeSpan GetTimeSinceLastLoad() => DateTime.Now - File.LastWriteTime;
}
