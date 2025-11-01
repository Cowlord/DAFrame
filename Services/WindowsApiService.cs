using System;
using System.Runtime.InteropServices;

namespace DAFrame.Services;

/// <summary>
/// Service for interacting with Windows API to manipulate window states
/// </summary>
public class WindowsApiService
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, SetWindowPosFlags uFlags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(IntPtr hWnd, ShowWindowCommands nCmdShow);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPlacement(IntPtr hWnd, [In] ref WINDOWPLACEMENT lpwndpl);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AdjustWindowRect(ref RECT lpRect, uint dwStyle, bool bMenu);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AdjustWindowRectEx(ref RECT lpRect, uint dwStyle, bool bMenu, uint dwExStyle);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

    [DllImport("user32.dll")]
    private static extern bool UpdateWindow(IntPtr hWnd);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WINDOWPLACEMENT
    {
        public int length;
        public int flags;
        public int showCmd;
        public System.Drawing.Point ptMinPosition;
        public System.Drawing.Point ptMaxPosition;
        public System.Drawing.Rectangle rcNormalPosition;
    }

    [Flags]
    private enum SetWindowPosFlags : uint
    {
        SWP_NOSIZE = 0x0001,
        SWP_NOMOVE = 0x0002,
        SWP_NOZORDER = 0x0004,
        SWP_NOREDRAW = 0x0008,
        SWP_NOACTIVATE = 0x0010,
        SWP_FRAMECHANGED = 0x0020,
        SWP_SHOWWINDOW = 0x0040,
        SWP_HIDEWINDOW = 0x0080,
        SWP_NOCOPYBITS = 0x0100,
        SWP_NOOWNERZORDER = 0x0200,
        SWP_NOSENDCHANGING = 0x0400,
    }

    private enum ShowWindowCommands
    {
        Hide = 0,
        Normal = 1,
        ShowMinimized = 2,
        Maximize = 3,
        ShowMaximized = 3,
        ShowNoActivate = 4,
        Show = 5,
        Minimize = 6,
        ShowMinNoActive = 7,
        ShowNA = 8,
        Restore = 9,
        ShowDefault = 10,
        ForceMinimize = 11
    }

    private static readonly IntPtr HWND_TOP = new IntPtr(0);
    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const int GWL_STYLE = -16;
    private const int GWL_EXSTYLE = -20;
    private const int WS_MAXIMIZEBOX = 0x10000;
    private const int WS_MINIMIZEBOX = 0x20000;
    private const int WS_BORDER = 0x00800000;
    private const int WS_CAPTION = 0x00C00000;
    private const int WS_THICKFRAME = 0x00040000;
    private const int WS_SIZEBOX = 0x00040000;
    private const int WS_OVERLAPPED = 0x00000000;
    private const int WS_POPUP = unchecked((int)0x80000000);
    private const int WS_VISIBLE = 0x10000000;
    private const int WS_EX_TOPMOST = 0x00000008;

    // Window messages
    private const uint WM_SIZE = 0x0005;
    private const uint WM_MOVE = 0x0003;
    private const uint WM_PAINT = 0x000F;
    private const uint WM_DISPLAYCHANGE = 0x007E;

    public record WindowInfo(int X, int Y, int Width, int Height, bool IsValid);

    /// <summary>
    /// Find a window by its title
    /// </summary>
    public IntPtr FindWindowByTitle(string windowTitle)
    {
        return FindWindow(null, windowTitle);
    }

    /// <summary>
    /// Find the Dark Ages window
    /// </summary>
    public IntPtr FindDarkAgesWindow()
    {
        return FindWindow("Darkages", "Darkages");
    }

    /// <summary>
    /// Check if a window handle is valid
    /// </summary>
    public bool IsValidWindow(IntPtr hWnd)
    {
        return hWnd != IntPtr.Zero && IsWindow(hWnd);
    }

    /// <summary>
    /// Get window position and size information
    /// </summary>
    public WindowInfo? GetWindowInfo(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return null;

        if (GetWindowRect(hWnd, out RECT rect))
        {
            return new WindowInfo(
                rect.Left,
                rect.Top,
                rect.Right - rect.Left,
                rect.Bottom - rect.Top,
                true
            );
        }

        return null;
    }

    /// <summary>
    /// Get the client area size (excluding borders and title bar)
    /// </summary>
    public (int Width, int Height) GetClientSize(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return (0, 0);

        if (GetClientRect(hWnd, out RECT clientRect))
        {
            return (clientRect.Right - clientRect.Left, clientRect.Bottom - clientRect.Top);
        }

        return (0, 0);
    }

    /// <summary>
    /// Calculate the window frame size (borders + title bar)
    /// </summary>
    public (int FrameWidth, int FrameHeight) GetFrameSize(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return (0, 0);

        GetWindowRect(hWnd, out RECT windowRect);
        GetClientRect(hWnd, out RECT clientRect);

        int windowWidth = windowRect.Right - windowRect.Left;
        int windowHeight = windowRect.Bottom - windowRect.Top;
        int clientWidth = clientRect.Right - clientRect.Left;
        int clientHeight = clientRect.Bottom - clientRect.Top;

        return (windowWidth - clientWidth, windowHeight - clientHeight);
    }

    /// <summary>
    /// Resize and reposition a window using CLIENT AREA dimensions
    /// </summary>
    public bool ResizeWindowByClientArea(IntPtr hWnd, int x, int y, int clientWidth, int clientHeight)
    {
        if (!IsValidWindow(hWnd))
            return false;

        // Get the frame size
        var (frameWidth, frameHeight) = GetFrameSize(hWnd);

        // Calculate the actual window size needed
        int actualWidth = clientWidth + frameWidth;
        int actualHeight = clientHeight + frameHeight;

        // Use the regular resize with calculated dimensions
        return ResizeWindow(hWnd, x, y, actualWidth, actualHeight);
    }

    /// <summary>
    /// Get detailed window style information
    /// </summary>
    public string GetWindowStyleInfo(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return "Invalid window";

        int style = GetWindowLong(hWnd, GWL_STYLE);
        int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);

        var styleList = new System.Collections.Generic.List<string>();

        if ((style & WS_BORDER) != 0) styleList.Add("BORDER");
        if ((style & WS_CAPTION) != 0) styleList.Add("CAPTION");
        if ((style & WS_THICKFRAME) != 0) styleList.Add("THICKFRAME");
        if ((style & WS_POPUP) != 0) styleList.Add("POPUP");
        if ((style & WS_MAXIMIZEBOX) != 0) styleList.Add("MAXIMIZEBOX");
        if ((style & WS_MINIMIZEBOX) != 0) styleList.Add("MINIMIZEBOX");
        if ((exStyle & WS_EX_TOPMOST) != 0) styleList.Add("TOPMOST");

        return $"Style: 0x{style:X8} | {string.Join(", ", styleList)}";
    }

    /// <summary>
    /// Resize and reposition a window - AGGRESSIVE MODE with all methods
    /// </summary>
    public (bool Success, string Method) ResizeWindowAggressive(IntPtr hWnd, int x, int y, int width, int height)
    {
        if (!IsValidWindow(hWnd))
            return (false, "Invalid window handle");

        var methods = new System.Collections.Generic.List<string>();

        // Save original position/size
        GetWindowRect(hWnd, out RECT originalRect);

        // METHOD 1: WINDOWPLACEMENT (most reliable for some games)
        try
        {
            WINDOWPLACEMENT placement = new WINDOWPLACEMENT
            {
                length = Marshal.SizeOf(typeof(WINDOWPLACEMENT))
            };

            if (GetWindowPlacement(hWnd, ref placement))
            {
                placement.showCmd = (int)ShowWindowCommands.Normal;
                placement.rcNormalPosition = new System.Drawing.Rectangle(x, y, x + width, y + height);

                if (SetWindowPlacement(hWnd, ref placement))
                {
                    methods.Add("WINDOWPLACEMENT");
                    System.Threading.Thread.Sleep(100);
                }
            }
        }
        catch { }

        // METHOD 2: ShowWindow(Restore) + SetWindowPos
        ShowWindow(hWnd, ShowWindowCommands.Restore);
        System.Threading.Thread.Sleep(50);

        bool setWinPos1 = SetWindowPos(
            hWnd,
            IntPtr.Zero,
            x, y, width, height,
            SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_NOACTIVATE
        );
        if (setWinPos1) methods.Add("SetWindowPos1");

        System.Threading.Thread.Sleep(50);

        // METHOD 3: MoveWindow (brute force)
        bool moveWin = MoveWindow(hWnd, x, y, width, height, true);
        if (moveWin) methods.Add("MoveWindow");

        System.Threading.Thread.Sleep(50);

        // METHOD 4: SetWindowPos with FRAMECHANGED
        bool setWinPos2 = SetWindowPos(
            hWnd,
            IntPtr.Zero,
            x, y, width, height,
            SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_FRAMECHANGED
        );
        if (setWinPos2) methods.Add("SetWindowPos2+FRAMECHANGED");

        // METHOD 5: Try with SHOWWINDOW flag
        bool setWinPos3 = SetWindowPos(
            hWnd,
            HWND_TOP,
            x, y, width, height,
            SetWindowPosFlags.SWP_SHOWWINDOW
        );
        if (setWinPos3) methods.Add("SetWindowPos3+SHOWWINDOW");

        System.Threading.Thread.Sleep(50);

        // METHOD 6: Force redraw
        SetWindowPos(
            hWnd,
            IntPtr.Zero,
            0, 0, 0, 0,
            SetWindowPosFlags.SWP_NOMOVE | SetWindowPosFlags.SWP_NOSIZE |
            SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_FRAMECHANGED
        );

        // Bring to foreground
        SetForegroundWindow(hWnd);

        // Check if anything changed
        GetWindowRect(hWnd, out RECT newRect);
        bool changed = newRect.Left != originalRect.Left ||
                      newRect.Top != originalRect.Top ||
                      (newRect.Right - newRect.Left) != (originalRect.Right - originalRect.Left) ||
                      (newRect.Bottom - newRect.Top) != (originalRect.Bottom - originalRect.Top);

        string methodsUsed = methods.Count > 0 ? string.Join(", ", methods) : "None succeeded";
        return (changed, methodsUsed);
    }

    /// <summary>
    /// Resize and reposition a window
    /// </summary>
    public bool ResizeWindow(IntPtr hWnd, int x, int y, int width, int height)
    {
        if (!IsValidWindow(hWnd))
            return false;

        // Method 1: Restore window first
        ShowWindow(hWnd, ShowWindowCommands.Restore);
        System.Threading.Thread.Sleep(50);

        // Method 2: Try SetWindowPos with no flags that might interfere
        bool result1 = SetWindowPos(
            hWnd,
            IntPtr.Zero,
            x, y, width, height,
            SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_NOACTIVATE
        );

        System.Threading.Thread.Sleep(50);

        // Method 3: Use MoveWindow as backup
        bool result2 = MoveWindow(hWnd, x, y, width, height, true);

        // Method 4: Force with SetWindowPos again with FRAMECHANGED
        SetWindowPos(
            hWnd,
            IntPtr.Zero,
            x, y, width, height,
            SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_FRAMECHANGED
        );

        // Bring to foreground
        SetForegroundWindow(hWnd);

        return result1 || result2;
    }

    /// <summary>
    /// Restore window to normal state
    /// </summary>
    public bool RestoreWindow(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return false;

        bool result = ShowWindow(hWnd, ShowWindowCommands.Restore);
        SetForegroundWindow(hWnd);
        return result;
    }

    /// <summary>
    /// Minimize window
    /// </summary>
    public bool MinimizeWindow(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return false;

        // Use SW_MINIMIZE (6) which is more reliable
        bool result = ShowWindow(hWnd, ShowWindowCommands.Minimize);

        // Also try ForceMinimize as backup
        if (!result)
        {
            result = ShowWindow(hWnd, ShowWindowCommands.ForceMinimize);
        }

        return result;
    }

    /// <summary>
    /// Maximize window
    /// </summary>
    public bool MaximizeWindow(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return false;

        // First restore, then maximize
        ShowWindow(hWnd, ShowWindowCommands.Restore);
        System.Threading.Thread.Sleep(50);

        bool result = ShowWindow(hWnd, ShowWindowCommands.ShowMaximized);
        SetForegroundWindow(hWnd);

        return result;
    }

    /// <summary>
    /// Convert window to borderless mode (removes title bar and borders)
    /// This is the "nuclear option" for games that resist normal resizing
    /// ULTRA AGGRESSIVE VERSION - tries multiple resize attempts
    /// </summary>
    public (bool Success, string Message) MakeBorderless(IntPtr hWnd, int x, int y, int width, int height)
    {
        if (!IsValidWindow(hWnd))
            return (false, "Invalid window handle");

        try
        {
            // Get current style
            int currentStyle = GetWindowLong(hWnd, GWL_STYLE);
            int currentExStyle = GetWindowLong(hWnd, GWL_EXSTYLE);

            // Hide window temporarily for style change
            ShowWindow(hWnd, ShowWindowCommands.Hide);
            System.Threading.Thread.Sleep(50);

            // Remove all window decorations (title bar, borders, resize handles)
            int newStyle = currentStyle;
            newStyle &= ~WS_CAPTION;      // Remove title bar
            newStyle &= ~WS_THICKFRAME;   // Remove resize border
            newStyle &= ~WS_MINIMIZEBOX;  // Remove minimize button
            newStyle &= ~WS_MAXIMIZEBOX;  // Remove maximize button
            newStyle &= ~WS_BORDER;       // Remove border
            newStyle |= WS_POPUP;         // Make it a popup window
            newStyle |= WS_VISIBLE;       // Keep it visible

            // Apply new style
            SetWindowLong(hWnd, GWL_STYLE, newStyle);

            // Show window again
            ShowWindow(hWnd, ShowWindowCommands.Show);
            System.Threading.Thread.Sleep(50);

            // AGGRESSIVE RESIZE - Try multiple methods in sequence

            // Method 1: SetWindowPos with FRAMECHANGED
            SetWindowPos(
                hWnd,
                IntPtr.Zero,
                0, 0, 0, 0,
                SetWindowPosFlags.SWP_NOMOVE | SetWindowPosFlags.SWP_NOSIZE |
                SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_FRAMECHANGED
            );
            System.Threading.Thread.Sleep(50);

            // Method 2: Multiple SetWindowPos attempts
            for (int i = 0; i < 3; i++)
            {
                SetWindowPos(hWnd, HWND_TOP, x, y, width, height, SetWindowPosFlags.SWP_FRAMECHANGED);
                System.Threading.Thread.Sleep(30);
                MoveWindow(hWnd, x, y, width, height, true);
                System.Threading.Thread.Sleep(30);
            }

            // Method 3: Send WM_SIZE message to force acknowledgment
            int lParam = (height << 16) | (width & 0xFFFF);
            SendMessage(hWnd, WM_SIZE, IntPtr.Zero, (IntPtr)lParam);
            System.Threading.Thread.Sleep(50);

            // Method 4: Invalidate and force redraw
            InvalidateRect(hWnd, IntPtr.Zero, true);
            UpdateWindow(hWnd);
            System.Threading.Thread.Sleep(50);

            // Method 5: Final positioning attempt
            SetWindowPos(
                hWnd,
                HWND_TOPMOST,
                x, y, width, height,
                SetWindowPosFlags.SWP_SHOWWINDOW
            );
            System.Threading.Thread.Sleep(100);

            // Remove topmost flag
            SetWindowPos(
                hWnd,
                HWND_TOP,
                0, 0, 0, 0,
                SetWindowPosFlags.SWP_NOMOVE | SetWindowPosFlags.SWP_NOSIZE | SetWindowPosFlags.SWP_NOACTIVATE
            );

            SetForegroundWindow(hWnd);

            // Verify the result
            GetWindowRect(hWnd, out RECT finalRect);
            int actualWidth = finalRect.Right - finalRect.Left;
            int actualHeight = finalRect.Bottom - finalRect.Top;

            string sizeInfo = $"Target: {width}×{height} | Actual: {actualWidth}×{actualHeight}";
            return (true, $"Borderless applied. Style: 0x{currentStyle:X8}→0x{newStyle:X8} | {sizeInfo}");
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Restore window decorations (reverse of MakeBorderless)
    /// </summary>
    public (bool Success, string Message) RestoreWindowStyle(IntPtr hWnd)
    {
        if (!IsValidWindow(hWnd))
            return (false, "Invalid window handle");

        try
        {
            // Get current style
            int currentStyle = GetWindowLong(hWnd, GWL_STYLE);

            // Restore typical windowed mode decorations
            int newStyle = currentStyle;
            newStyle &= ~WS_POPUP;        // Remove popup style
            newStyle |= WS_CAPTION;       // Add title bar
            newStyle |= WS_THICKFRAME;    // Add resize border
            newStyle |= WS_MINIMIZEBOX;   // Add minimize button
            newStyle |= WS_MAXIMIZEBOX;   // Add maximize button
            newStyle |= WS_VISIBLE;       // Keep visible

            // Apply new style
            SetWindowLong(hWnd, GWL_STYLE, newStyle);

            // Force window to update its frame
            SetWindowPos(
                hWnd,
                IntPtr.Zero,
                0, 0, 0, 0,
                SetWindowPosFlags.SWP_NOMOVE | SetWindowPosFlags.SWP_NOSIZE |
                SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_FRAMECHANGED
            );

            SetForegroundWindow(hWnd);

            return (true, $"Window style restored. Style changed from 0x{currentStyle:X8} to 0x{newStyle:X8}");
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }
}
