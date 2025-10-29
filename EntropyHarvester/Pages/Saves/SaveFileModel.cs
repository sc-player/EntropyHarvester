using EntropyHarvester.Code.IO;

namespace EntropyHarvester.Pages.Saves;

public class SaveFileModel(FileInfo file) : SaveFile(file)
{
    public Command? _command;
    public Command Command => _command ??= new(async () =>
    {
        File.LastWriteTime = DateTime.Now;
        await Shell.Current.GoToAsync($"///{nameof(MainPage)}", true);
    });

    public string Display => $"{SaveName} - {CreationTime}";

    public SaveFileModel(SaveFile file) : this(file.File)
    {
    }
}
