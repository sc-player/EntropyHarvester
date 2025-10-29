using EntropyHarvester.Pages.Models.ReusableControls;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class UpgradeTemplate : ContentView
{
    private UpgradeDrawable? _drawable;
    private UpgradeTemplateModel? _model;

    public UpgradeTemplate()
    {
        InitializeComponent();

        // Set up drawing when layout is ready
        Loaded += OnLoaded;
        SizeChanged += (_, _) => InvalidateConnections();
        BindingContextChanged += (_, _) => SetModel();
    }

    protected void SetModel()
    {
        _model = BindingContext as UpgradeTemplateModel ?? _model;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        // Create drawable and attach it to the GraphicsView
        _drawable = new UpgradeDrawable(ParentNode, ChildNodes);
        ConnectionsView.Drawable = _drawable;

        // Re-draw when the container's children change (items added/removed)
        if (ChildNodes?.BindingContext is UpgradeTemplateModel upgrade && upgrade is not null)
        {
            upgrade.Children.CollectionChanged += (_, _) => InvalidateConnections();
        }

        // Listen for layout changes on parent and children to update drawing
        ParentNode.SizeChanged += (_, __) => InvalidateConnections();
        ChildNodes?.SizeChanged += (_, __) => InvalidateConnections();

        // Force an initial draw
        InvalidateConnections();
    }

    private void InvalidateConnections() => ConnectionsView?.Invalidate();
}