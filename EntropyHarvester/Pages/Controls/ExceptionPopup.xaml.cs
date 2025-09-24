using CommunityToolkit.Maui.Views;

namespace EntropyHarvester.Pages.Controls
{
    public partial class ExceptionPopup : Popup
    {
        
        public ExceptionPopup(Exception ex)
        {
            InitializeComponent();
            BindingContext = ex;
        }

        private async Task CloseButton_Clicked(object sender, EventArgs e)
        {
            await CloseAsync();
        }
    }
}