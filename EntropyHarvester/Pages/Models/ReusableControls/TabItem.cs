namespace EntropyHarvester.Pages.Models.ReusableControls;

public class TabItem(string title, Command command)
{
    public string Title { get; set; } = title;
    public Command Command { get; set; } = command;
}
