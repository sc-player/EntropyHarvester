using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Pages.Models.ReusableControls;
using EntropyHarvester.Pages.Saves;
using System.Collections.ObjectModel;

namespace EntropyHarvester.Pages.MainPage.Nav;

public partial class MainNavModel : ObservableObject
{
    public ObservableCollection<TabItem> Tabs =>
    [
        new TabItem("Protean Life", GoToPrestige),
        new TabItem("Instances", GoToLoadPage),
        new TabItem("Options", GoToOptionsPage),
        new TabItem("Exit", Exit)
    ];

    public Command GoToPrestige => new(() =>
    {

    });

    public Command GoToLoadPage => new(async () =>
    {
        await Shell.Current.GoToAsync(nameof(Instances), true);
    });

    public Command GoToOptionsPage => new(async () =>
    {
        await Shell.Current.GoToAsync(nameof(Options), true);
    });

    private Command? _exitCommand;
    public Command Exit => _exitCommand ??= new Command(() => Application.Current?.Quit());
}
