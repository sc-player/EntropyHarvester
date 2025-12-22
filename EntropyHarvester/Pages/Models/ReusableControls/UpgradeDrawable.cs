using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;

namespace EntropyHarvester.Pages.Models.ReusableControls;

public class UpgradeDrawable(VisualElement source, Layout container, PrestigeAmount? nextPrestige = null) : IDrawable
{
    private const int LINE_MARGIN = 20;

    private readonly VisualElement _source = source ?? throw new ArgumentNullException(nameof(source));
    private readonly Layout _container = container ?? throw new ArgumentNullException(nameof(container));
    private readonly PrestigeAmount? _nextPrestige = nextPrestige;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (_source.Width <= 0 || _source.Height <= 0 || _container.Children.Count == 0)
        {
            return;
        }

        canvas.StrokeColor = Colors.White;
        canvas.StrokeSize = 10;

        VisualElement relativeRoot = _source.Parent as VisualElement ?? _source;

        Point sourceCenter = new (_source.X + _source.Width / 2.0, _source.Y + _source.Height);

        IEnumerable<Point> centers = _container.Children
            .OfType<VisualElement>()
            .Select(c => (c is LazyPresenter lp && lp.Content is VisualElement inner && lp.IsVisible) ? inner : null)
            .Where(v => v is not null && v.Width > 0 && v.Height > 0 && v.IsVisible)
            .Select(v => GetAbsoluteCenter(v!, relativeRoot));

        if (centers.Any())
        {
            canvas.DrawLine((float)sourceCenter.X, (float)sourceCenter.Y, (float)sourceCenter.X, (float)sourceCenter.Y + LINE_MARGIN);
        }
        else if (_nextPrestige is not null && _nextPrestige.IsVisible)
        {
            canvas.DrawLine((float)sourceCenter.X, (float)sourceCenter.Y, (float)sourceCenter.X, (float)sourceCenter.Y + LINE_MARGIN * 2);
        }

        foreach (Point center in centers)
        {
            if (sourceCenter.X != center.X)
            {
                canvas.DrawLine((float)sourceCenter.X, (float)sourceCenter.Y + LINE_MARGIN, (float)center.X, (float)sourceCenter.Y + LINE_MARGIN);
            }
            canvas.DrawLine((float)center.X, (float)sourceCenter.Y + LINE_MARGIN, (float)center.X, (float)center.Y + LINE_MARGIN);
        }
    }

    private static Point GetAbsoluteCenter(VisualElement view, VisualElement relativeTo)
    {
        double x = view.X;
        double y = view.Y;
        VisualElement? parent = view.Parent as VisualElement;

        while (parent != null && parent != relativeTo)
        {
            x += parent.X;
            y += parent.Y;
            parent = parent.Parent as VisualElement;
        }

        return new (x + view.Width / 2.0, y);
    }
}