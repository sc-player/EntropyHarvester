using System.ComponentModel;
using EntropyHarvester.Pages.Models.ReusableControls;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class UpgradeTemplate : ContentView
{
    private UpgradeDrawable? _drawable;
    private UpgradeTemplateModel? _model;

    public UpgradeTemplate()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        SizeChanged += (_, _) => InvalidateConnections();
        BindingContextChanged += (_, _) => SetModel();
    }

    private void OnButtonClicked(object? sender, EventArgs e)
    {
        AttachDrawableAndWireEvents();
    }

    protected void SetModel()
    {
        _model = BindingContext as UpgradeTemplateModel ?? _model;
        _model?.OnButtonClicked += OnButtonClicked;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (ConnectionsView is null)
        {
            return;
        }

        if (ConnectionsView.Handler is null)
        {
            ConnectionsView.HandlerChanged += OnConnectionsViewHandlerChanged;
        }
        else
        {
            AttachDrawableAndWireEvents();
        }
    }

    private void OnConnectionsViewHandlerChanged(object? sender, EventArgs e)
    {
        ConnectionsView.HandlerChanged -= OnConnectionsViewHandlerChanged;
        AttachDrawableAndWireEvents();
    }

    private void AttachDrawableAndWireEvents()
    {
        _drawable = new UpgradeDrawable(ParentNode, ChildNodes, _model?.Prestige?.NextPrestige);
        ConnectionsView.Drawable = _drawable;

        if (ChildNodes?.BindingContext is UpgradeTemplateModel upgrade && upgrade is not null)
        {
            upgrade.LeftBranch?.PropertyChanged += (_, _) => InvalidateConnections();
            upgrade.ChildNode?.PropertyChanged += (_, _) => InvalidateConnections();
            upgrade.RightBranch?.PropertyChanged += (_, _) => InvalidateConnections();
        }

        ParentNode.SizeChanged += (_, __) => InvalidateConnections();
        ChildNodes?.SizeChanged += (_, __) => InvalidateConnections();

        InvalidateConnections();
    }

    private void InvalidateConnections() => 
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ConnectionsView?.Invalidate();
        });
}