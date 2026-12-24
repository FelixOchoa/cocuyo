using System.Runtime.InteropServices;

namespace Cocuyo.Prototypes.GlassDock;

internal static partial class NativeMethods
{
    internal const int WM_NCACTIVATE = 0x0086;
    internal const int GWL_EXSTYLE = -20;
    internal const int WS_POPUP = unchecked((int)0x80000000);
    internal const int WS_EX_TRANSPARENT = 0x00000020;
    internal const int WS_EX_TOPMOST = 0x00000008;
    internal const int WS_EX_TOOLWINDOW = 0x00000080;
    internal const int WS_EX_NOREDIRECTIONBITMAP = 0x00200000;
    internal const int WS_EX_NOACTIVATE = 0x08000000;

    internal const int DWMWA_USE_HOSTBACKDROPBRUSH = 17;
    internal const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    internal const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    internal const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
    internal const int DWMWCP_DONOTROUND = 1;
    internal const int DWMWCP_ROUND = 2;
    internal const int DWMSBT_TRANSIENTWINDOW = 3;

    [StructLayout(LayoutKind.Sequential)]
    internal struct Margins
    {
        internal int Left, Right, Top, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct DispatcherQueueOptions
    {
        internal int Size, ThreadType, ApartmentType;
    }

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint window, int attribute, in int value, int size);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmExtendFrameIntoClientArea(nint window, in Margins margins);

    [LibraryImport("CoreMessaging.dll")]
    private static partial int CreateDispatcherQueueController(DispatcherQueueOptions options, out nint controller);

    [LibraryImport("user32.dll", EntryPoint = "DefWindowProcW")]
    internal static partial nint DefWindowProc(nint window, int message, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    internal static partial nint SendMessage(nint window, int message, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static partial nint GetWindowLongPtr(nint window, int index);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static partial nint SetWindowLongPtr(nint window, int index, nint value);

    internal static void SetDwmAttribute(nint window, int attribute, int value) =>
        Marshal.ThrowExceptionForHR(DwmSetWindowAttribute(window, attribute, in value, sizeof(int)));

    internal static void ExtendFrame(nint window)
    {
        var margins = new Margins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
        Marshal.ThrowExceptionForHR(DwmExtendFrameIntoClientArea(window, in margins));
    }

    internal static void AddExtendedStyle(nint window, int style) =>
        SetWindowLongPtr(window, GWL_EXSTYLE, GetWindowLongPtr(window, GWL_EXSTYLE) | style);

    /// <summary>Creates the dispatcher queue that Windows.UI.Composition needs on this thread.</summary>
    internal static nint CreateDispatcherQueue()
    {
        const int currentThread = 2;
        const int noApartment = 0;
        var options = new DispatcherQueueOptions
        {
            Size = Marshal.SizeOf<DispatcherQueueOptions>(),
            ThreadType = currentThread,
            ApartmentType = noApartment,
        };
        Marshal.ThrowExceptionForHR(CreateDispatcherQueueController(options, out nint controller));
        return controller;
    }
}
