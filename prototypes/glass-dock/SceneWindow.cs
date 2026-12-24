using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Cocuyo.Prototypes.GlassDock;

/// <summary>A known, high-contrast background placed behind the dock, still or moving.</summary>
internal sealed class SceneWindow : Window
{
    internal SceneWindow(bool moving)
    {
        Title = "Cocuyo glass prototype scene";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        Width = 760;
        Height = 180;
        Rect area = SystemParameters.WorkArea;
        double center = area.Left + ((area.Width - Width) / 2);
        Left = center;
        Top = area.Bottom - Height;
        Content = new SceneVisual();

        if (moving)
        {
            Loaded += (_, _) => BeginAnimation(LeftProperty, new DoubleAnimation(center - 120, center + 120, TimeSpan.FromSeconds(2))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
            });
        }
    }

    private sealed class SceneVisual : FrameworkElement
    {
        protected override void OnRender(DrawingContext context)
        {
            string[] colors = ["#E39A2D", "#5B1D49", "#D43D4F", "#F7F7F4", "#2B606C", "#0C2328"];
            double width = ActualWidth / colors.Length;
            for (int i = 0; i < colors.Length; i++)
            {
                var fill = (Brush)new BrushConverter().ConvertFromInvariantString(colors[i])!;
                context.DrawRectangle(fill, null, new Rect(i * width, 0, width + 1, ActualHeight));
            }

            var typeface = new Typeface("Segoe UI");
            for (int line = 0; line < 7; line++)
            {
                var text = new FormattedText(
                    string.Concat(Enumerable.Repeat("Cocuyo glass test ", 9)),
                    CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 15, Brushes.Gray,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);
                context.DrawText(text, new Point(8, 6 + (line * 25)));
            }
        }
    }
}
