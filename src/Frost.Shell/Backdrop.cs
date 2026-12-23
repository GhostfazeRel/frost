using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Frost.Shell;

public static class Backdrop
{
    public static bool TryApply(Window window, bool dark)
    {
        try
        {
            if (Environment.OSVersion.Version.Build < 22621) return false;
            IntPtr hwnd = new WindowInteropHelper(window).EnsureHandle();
            if (hwnd == IntPtr.Zero) return false;

            int v = dark ? 1 : 0;
            Native.DwmSetWindowAttribute(hwnd, 20, ref v, sizeof(int)); // dark mode: cosmetic, ignore failure
            v = 3; // DWMSBT_TRANSIENTWINDOW (acrylic)
            if (Native.DwmSetWindowAttribute(hwnd, 38, ref v, sizeof(int)) < 0) return false;
            v = 2; // DWMWCP_ROUND
            Native.DwmSetWindowAttribute(hwnd, 33, ref v, sizeof(int));

            var m = new Native.MARGINS { l = -1, r = -1, t = -1, b = -1 };
            if (Native.DwmExtendFrameIntoClientArea(hwnd, ref m) < 0) return false;
            var src = HwndSource.FromHwnd(hwnd);
            if (src?.CompositionTarget != null) src.CompositionTarget.BackgroundColor = Colors.Transparent;
            return true;
        }
        catch { return false; }
    }

    /// <summary>Keeps the glass see-through while another window has focus (Windows turns acrylic solid on inactive windows).
    /// Call after SourceInitialized has been raised: the newest hook runs first, and WindowChrome's own hook would otherwise swallow the message.</summary>
    public static void KeepWhenInactive(Window window) =>
        HwndSource.FromHwnd(new WindowInteropHelper(window).Handle)?.AddHook(KeepActiveHook);

    /// <summary>Stops Windows drawing its own minimize/maximize/close buttons, which show through the glass behind ours.
    /// Call after SourceInitialized has been raised: WindowChrome has created the window menu by then, so right-clicking the title bar still opens it.
    /// Windows no longer handles Alt+Space without this style, so the window has to.</summary>
    public static void HideSystemButtons(Window window)
    {
        const int GWL_STYLE = -16, WS_SYSMENU = 0x00080000;
        IntPtr hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;
        Native.SetWindowLong(hwnd, GWL_STYLE, Native.GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        // SWP_NOSIZE | NOMOVE | NOZORDER | NOACTIVATE | FRAMECHANGED | NOOWNERZORDER: apply the new style, change nothing else
        Native.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 0x0237);
    }

    private static IntPtr KeepActiveHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WM_NCACTIVATE = 0x0086;
        if (msg != WM_NCACTIVATE) return IntPtr.Zero;
        handled = true;
        // Only the frame is told it is still active; real focus and activation are unaffected. lParam -1: don't repaint the caption.
        return Native.DefWindowProc(hwnd, msg, new IntPtr(1), new IntPtr(-1));
    }
}
