using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cocuyo.Prototypes.GlassDock;

/// <summary>Static sample content, identical in every variant.</summary>
internal sealed partial class DockContent : UserControl
{
    internal DockContent(double radius, Color fill)
    {
        InitializeComponent();
        Surface.CornerRadius = new CornerRadius(radius);
        Surface.Background = new SolidColorBrush(fill);
    }
}
