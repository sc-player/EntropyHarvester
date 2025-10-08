using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Pages.Models.ReusableControls;
using EntropyHarvester.Pages.Saves;
using EntropyHarvester.Pages.Options;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.MainPage.Nav
{
    public class MainNavModel : ObservableObject
    {
        public ObservableCollection<TabItem> Tabs =>
        [
            new TabItem("Protean Life",GoToPrestige),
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
}
