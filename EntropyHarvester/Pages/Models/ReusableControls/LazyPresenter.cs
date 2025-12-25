namespace EntropyHarvester.Pages.Models.ReusableControls;

public partial class LazyPresenter : ContentView
{
    public enum BranchPosition
    {
        None,
        Left,
        Center,
        Right
    }

    public static readonly BindableProperty ItemProperty =
        BindableProperty.Create(nameof(Item), typeof(object), typeof(LazyPresenter), null, propertyChanged: OnItemChanged);

    public static readonly BindableProperty TemplateProperty =
        BindableProperty.Create(nameof(Template), typeof(DataTemplate), typeof(LazyPresenter), default(DataTemplate));

    public BranchPosition Branch { get; set; } = BranchPosition.Center;

    public object? Item
    {
        get => GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public DataTemplate? Template
    {
        get => GetValue(TemplateProperty) as DataTemplate;
        set => SetValue(TemplateProperty, value);
    }

    private static void OnItemChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        LazyPresenter? self = bindable as LazyPresenter;
        self?.UpdateContent();
    }

    private void UpdateContent()
    {
        WidthRequest = -1;
        object? created = Template?.CreateContent();
        if(created is null)
        {
            Content = null;
            IsVisible = false;
        }
        else if (created is View view)
        {
            IsVisible = true;
            view.BindingContext = Item;
            view.HorizontalOptions = HorizontalOptions;
            view.Margin = new Thickness(0);
            Content = view;

            if (Branch != BranchPosition.None)
            {
                Border? parent = view.FindByName<Border>("ParentNode");
                //parent?.HorizontalOptions = Branch switch
                //{
                //    BranchPosition.Left => LayoutOptions.End,
                //    BranchPosition.Center => LayoutOptions.Center,
                //    BranchPosition.Right => LayoutOptions.Start,
                //    _ => throw new ArgumentOutOfRangeException(nameof(Branch))
                //};
                Grid? grid = view.FindByName<Grid>("UpgradeTemplateGrid");
                //grid?.SetColumn(parent, Branch switch
                //{
                //    BranchPosition.Left => 2,
                //    BranchPosition.Center => 1,
                //    BranchPosition.Right => 0,
                //    _ => throw new ArgumentOutOfRangeException(nameof(Branch))
                //});
            }
        }
        else if (created is Element element)
        {
            element.BindingContext = Item;
            Content = element as View;
            IsVisible = Content != null;
        }
    }
}