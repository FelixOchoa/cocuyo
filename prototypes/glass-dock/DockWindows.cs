using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Cocuyo.Prototypes.GlassDock;

/// <summary>Shared size, position and behavior of every dock variant.</summary>
internal abstract class DockWindow : Window
{
    internal const double DockWidth = 428;
    internal const double DockHeight = 56;
    internal const double DockRadius = 18;

    protected DockWindow()
    {
        Title = "Cocuyo glass prototype";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        Background = Brushes.Transparent;
        Width = DockWidth;
        Height = DockHeight;
        Rect area = SystemParameters.WorkArea;
        Left = area.Left + ((area.Width - DockWidth) / 2);
        Top = area.Bottom - DockHeight - 12;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        NativeMethods.AddExtendedStyle(
            new WindowInteropHelper(this).Handle,
            NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW);
    }
}

/// <summary>Variant without blur: a layered window with a translucent fill.</summary>
internal sealed class TranslucentDockWindow : DockWindow
{
    internal TranslucentDockWindow()
    {
        AllowsTransparency = true;
        Content = new DockContent(DockRadius, Color.FromArgb(0xC8, 0x12, 0x24, 0x29));
    }
}

/// <summary>Variant with the documented Windows 11 acrylic backdrop. Windows sets the radius.</summary>
internal sealed class SystemBackdropDockWindow : DockWindow
{
    internal SystemBackdropDockWindow() => Content = new DockContent(8, Colors.Transparent);

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var source = (HwndSource)PresentationSource.FromVisual(this);
        source.CompositionTarget.BackgroundColor = Colors.Transparent;
        source.AddHook(KeepBackdropActive);

        nint handle = source.Handle;
        NativeMethods.ExtendFrame(handle);
        NativeMethods.SetDwmAttribute(handle, NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE, 1);
        NativeMethods.SetDwmAttribute(handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, NativeMethods.DWMWCP_ROUND);
        NativeMethods.SetDwmAttribute(handle, NativeMethods.DWMWA_SYSTEMBACKDROP_TYPE, NativeMethods.DWMSBT_TRANSIENTWINDOW);
        ContentRendered += (_, _) => NativeMethods.SendMessage(handle, NativeMethods.WM_NCACTIVATE, 1, 0);
    }

    // Windows replaces acrylic with a solid color on inactive windows, and a dock never activates.
    private static nint KeepBackdropActive(nint window, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message != NativeMethods.WM_NCACTIVATE)
        {
            return 0;
        }

        handled = true;
        return NativeMethods.DefWindowProc(window, message, 1, lParam);
    }
}

/// <summary>Variant with a Windows.UI.Composition backdrop below a transparent WPF window.</summary>
internal sealed class CompositionDockWindow : DockWindow
{
    private CompositionBackdrop? _backdrop;

    internal CompositionDockWindow()
    {
        AllowsTransparency = true;
        Content = new DockContent(DockRadius, Colors.Transparent);
        SourceInitialized += (_, _) =>
        {
            double scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
            _backdrop = new CompositionBackdrop(
                new Rect(Left * scale, Top * scale, DockWidth * scale, DockHeight * scale),
                DockRadius * scale);

            // An owned window always stays above its owner.
            new WindowInteropHelper(this).Owner = _backdrop.Handle;
        };
        Closed += (_, _) => _backdrop?.Dispose();
    }
}
