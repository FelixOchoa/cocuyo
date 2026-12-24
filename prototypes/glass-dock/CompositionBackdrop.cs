using System.Numerics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;
using WinRT;

namespace Cocuyo.Prototypes.GlassDock;

/// <summary>A click-through window that shows a blurred, tinted and rounded view of what is behind it.</summary>
internal sealed class CompositionBackdrop : IDisposable
{
    private readonly nint _dispatcherQueueController;
    private readonly HwndSource _window;
    private readonly Compositor _compositor;
    private readonly DesktopWindowTarget _target;

    internal CompositionBackdrop(Rect bounds, double radius)
    {
        _dispatcherQueueController = NativeMethods.CreateDispatcherQueue();
        _window = new HwndSource(new HwndSourceParameters("Cocuyo glass backdrop")
        {
            WindowStyle = NativeMethods.WS_POPUP,
            ExtendedWindowStyle = NativeMethods.WS_EX_NOREDIRECTIONBITMAP | NativeMethods.WS_EX_NOACTIVATE
                | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TRANSPARENT,
            PositionX = (int)bounds.X,
            PositionY = (int)bounds.Y,
            Width = (int)bounds.Width,
            Height = (int)bounds.Height,
        });
        NativeMethods.SetDwmAttribute(Handle, NativeMethods.DWMWA_USE_HOSTBACKDROPBRUSH, 1);
        NativeMethods.SetDwmAttribute(Handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, NativeMethods.DWMWCP_DONOTROUND);

        _compositor = new Compositor();
        _compositor.As<ICompositorDesktopInterop>().CreateDesktopWindowTarget(Handle, false, out nint target);
        try
        {
            _target = DesktopWindowTarget.FromAbi(target);
        }
        finally
        {
            Marshal.Release(target);
        }

        var size = new Vector2((float)bounds.Width, (float)bounds.Height);
        CompositionRoundedRectangleGeometry shape = _compositor.CreateRoundedRectangleGeometry();
        shape.Size = size;
        shape.CornerRadius = new Vector2((float)radius);

        ContainerVisual root = _compositor.CreateContainerVisual();
        root.Size = size;
        root.Clip = _compositor.CreateGeometricClip(shape);
        root.Children.InsertAtTop(Layer(_compositor.CreateHostBackdropBrush(), size));
        root.Children.InsertAtTop(Layer(
            _compositor.CreateColorBrush(Windows.UI.Color.FromArgb(0xA0, 0x12, 0x24, 0x29)), size));
        _target.Root = root;

        ShowWindow(Handle, 8);
    }

    internal nint Handle => _window.Handle;

    public void Dispose()
    {
        _target.Dispose();
        _compositor.Dispose();
        _window.Dispose();
        Marshal.Release(_dispatcherQueueController);
    }

    private SpriteVisual Layer(CompositionBrush brush, Vector2 size)
    {
        SpriteVisual visual = _compositor.CreateSpriteVisual();
        visual.Brush = brush;
        visual.Size = size;
        return visual;
    }

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(nint window, int command);

    [ComImport]
    [Guid("29E691FA-4567-4DCA-B319-D0F207EB6807")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ICompositorDesktopInterop
    {
        void CreateDesktopWindowTarget(nint window, [MarshalAs(UnmanagedType.Bool)] bool isTopmost, out nint target);
    }
}
