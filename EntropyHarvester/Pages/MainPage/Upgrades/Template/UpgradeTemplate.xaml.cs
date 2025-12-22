using System.ComponentModel;
using EntropyHarvester.Pages.Models.ReusableControls;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class UpgradeTemplate : ContentView
{
    private const double BaseSpacing = 0.0;
    private UpgradeDrawable? _drawable;
    private UpgradeTemplateModel? _model;

    public UpgradeTemplate()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        SizeChanged += (_, _) => InvalidateConnections();
        BindingContextChanged += (_, _) => SetModel();
        LeftPresenter.PropertyChanged += OnPresenterPropertyChanged;
        CenterPresenter.PropertyChanged += OnPresenterPropertyChanged;
        RightPresenter.PropertyChanged += OnPresenterPropertyChanged;
        UpdateColumns();
    }

    private void OnButtonClicked(object? sender, EventArgs e)
    {
        AttachDrawableAndWireEvents();
    }

    private void OnPresenterPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IsVisible))
        {
            UpdateColumns();
        }
    }

    private void UpdateColumns()
    {
        ColumnDefinition leftCol = ChildNodes.ColumnDefinitions[0];
        ColumnDefinition centerCol = ChildNodes.ColumnDefinitions[1];
        ColumnDefinition rightCol = ChildNodes.ColumnDefinitions[2];

        bool leftVisible = LeftPresenter.IsVisible;
        bool centerVisible = CenterPresenter.IsVisible;
        bool rightVisible = RightPresenter.IsVisible;

        if (!centerVisible && leftVisible && !rightVisible)
        {
            Grid.SetColumn(LeftPresenter, 1);
            Grid.SetColumn(CenterPresenter, 0);
            Grid.SetColumn(RightPresenter, 2);
        }
        else if (!centerVisible && rightVisible && !leftVisible)
        {
            Grid.SetColumn(RightPresenter, 1);
            Grid.SetColumn(CenterPresenter, 0);
            Grid.SetColumn(LeftPresenter, 2);
        }
        else
        {
            Grid.SetColumn(LeftPresenter, 0);
            Grid.SetColumn(CenterPresenter, 1);
            Grid.SetColumn(RightPresenter, 2);
        }

        leftCol.Width = leftVisible ? GridLength.Auto : new GridLength(0);
        centerCol.Width = centerVisible ? GridLength.Auto : new GridLength(0);
        rightCol.Width = rightVisible ? GridLength.Auto : new GridLength(0);

        double spacing = 0.0;
        if ((leftVisible && centerVisible) || (centerVisible && rightVisible) || (!centerVisible && leftVisible && rightVisible))
        {
            spacing = BaseSpacing;
        }

        ChildNodes.ColumnSpacing = spacing;

        LeftPresenter.WidthRequest = -1;
        CenterPresenter.WidthRequest = -1;
        RightPresenter.WidthRequest = -1;

        if (LeftPresenter.Content is View leftView)
        {
            leftView.Margin = new Thickness(0);
        }

        if (CenterPresenter.Content is View centerView)
        {
            centerView.Margin = new Thickness(0);
        }

        if (RightPresenter.Content is View rightView)
        {
            rightView.Margin = new Thickness(0);
        }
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