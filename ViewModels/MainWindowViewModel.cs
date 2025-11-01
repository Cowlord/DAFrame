using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DAFrame.Services;

namespace DAFrame.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly WindowsApiService _windowsApi;
    private IntPtr _currentWindowHandle;

    [ObservableProperty]
    private string _windowTitle = "Darkages";

    [ObservableProperty]
    private int _windowX;

    [ObservableProperty]
    private int _windowY;

    [ObservableProperty]
    private int _windowWidth = 800;

    [ObservableProperty]
    private int _windowHeight = 600;

    [ObservableProperty]
    private string _statusMessage = "🐄 Ready to inspect Dark Ages window";

    [ObservableProperty]
    private bool _isWindowFound;

    [ObservableProperty]
    private bool _useClientArea = true;

    [ObservableProperty]
    private string _clientAreaInfo = "";

    [ObservableProperty]
    private string _windowStyleInfo = "";

    [ObservableProperty]
    private string _diagnosticInfo = "";

    public MainWindowViewModel()
    {
        _windowsApi = new WindowsApiService();
        _currentWindowHandle = IntPtr.Zero;
    }

    [RelayCommand]
    private void CheckWindow()
    {
        if (string.IsNullOrWhiteSpace(WindowTitle))
        {
            StatusMessage = "❌ Please enter a window title";
            IsWindowFound = false;
            return;
        }

        _currentWindowHandle = _windowsApi.FindWindowByTitle(WindowTitle);

        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = $"❌ Window '{WindowTitle}' not found";
            IsWindowFound = false;
            return;
        }

        var windowInfo = _windowsApi.GetWindowInfo(_currentWindowHandle);
        if (windowInfo != null)
        {
            WindowX = windowInfo.X;
            WindowY = windowInfo.Y;
            WindowWidth = windowInfo.Width;
            WindowHeight = windowInfo.Height;

            // Get client area info
            var (clientW, clientH) = _windowsApi.GetClientSize(_currentWindowHandle);
            var (frameW, frameH) = _windowsApi.GetFrameSize(_currentWindowHandle);

            ClientAreaInfo = $"Client: {clientW}×{clientH} | Frame: {frameW}×{frameH}";
            WindowStyleInfo = _windowsApi.GetWindowStyleInfo(_currentWindowHandle);
            StatusMessage = $"✅ Window: {windowInfo.Width}×{windowInfo.Height} at ({windowInfo.X}, {windowInfo.Y}) | Client: {clientW}×{clientH}";
            IsWindowFound = true;
        }
        else
        {
            StatusMessage = "❌ Could not retrieve window information";
            IsWindowFound = false;
        }
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task ResizeWindow()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        StatusMessage = "⏳ Resizing window with aggressive mode...";
        DiagnosticInfo = "Attempting multiple resize methods...";

        // Use aggressive mode
        var (success, methods) = _windowsApi.ResizeWindowAggressive(
            _currentWindowHandle,
            WindowX,
            WindowY,
            UseClientArea ? WindowWidth + _windowsApi.GetFrameSize(_currentWindowHandle).FrameWidth : WindowWidth,
            UseClientArea ? WindowHeight + _windowsApi.GetFrameSize(_currentWindowHandle).FrameHeight : WindowHeight
        );

        DiagnosticInfo = $"Methods used: {methods}";

        if (success)
        {
            // Wait for the window to settle
            await System.Threading.Tasks.Task.Delay(300);

            // Refresh the actual window info
            var windowInfo = _windowsApi.GetWindowInfo(_currentWindowHandle);
            if (windowInfo != null)
            {
                WindowX = windowInfo.X;
                WindowY = windowInfo.Y;
                WindowWidth = windowInfo.Width;
                WindowHeight = windowInfo.Height;

                var (clientW, clientH) = _windowsApi.GetClientSize(_currentWindowHandle);
                ClientAreaInfo = $"Client: {clientW}×{clientH}";
                WindowStyleInfo = _windowsApi.GetWindowStyleInfo(_currentWindowHandle);

                if (UseClientArea)
                {
                    StatusMessage = $"✅ Client area: {clientW}×{clientH} | Window: {windowInfo.Width}×{windowInfo.Height}";
                }
                else
                {
                    StatusMessage = $"✅ Window: {windowInfo.Width}×{windowInfo.Height} | Client: {clientW}×{clientH}";
                }
            }
            else
            {
                StatusMessage = $"✅ Window changed - {methods}";
            }
        }
        else
        {
            StatusMessage = $"❌ Failed to resize - Dark Ages may be blocking window changes";
            DiagnosticInfo = "Window appears resistant to resizing. This game may require DirectX wrapper or registry modifications.";
        }
    }

    [RelayCommand]
    private void RestoreWindow()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        bool success = _windowsApi.RestoreWindow(_currentWindowHandle);
        StatusMessage = success ? "✅ Window restored to normal state" : "❌ Failed to restore window";
    }

    [RelayCommand]
    private void MinimizeWindow()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        bool success = _windowsApi.MinimizeWindow(_currentWindowHandle);
        StatusMessage = success ? "✅ Window minimized" : "❌ Failed to minimize window";
    }

    [RelayCommand]
    private void MaximizeWindow()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        bool success = _windowsApi.MaximizeWindow(_currentWindowHandle);
        StatusMessage = success ? "✅ Window maximized" : "❌ Failed to maximize window";
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task ForceBorderless()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        StatusMessage = "⚡ Forcing borderless mode - removing window decorations...";
        DiagnosticInfo = "Applying borderless conversion...";

        var (success, message) = _windowsApi.MakeBorderless(
            _currentWindowHandle,
            WindowX,
            WindowY,
            WindowWidth,
            WindowHeight
        );

        if (success)
        {
            await System.Threading.Tasks.Task.Delay(300);

            // Refresh window info
            var windowInfo = _windowsApi.GetWindowInfo(_currentWindowHandle);
            if (windowInfo != null)
            {
                WindowX = windowInfo.X;
                WindowY = windowInfo.Y;
                WindowWidth = windowInfo.Width;
                WindowHeight = windowInfo.Height;

                var (clientW, clientH) = _windowsApi.GetClientSize(_currentWindowHandle);
                ClientAreaInfo = $"Client: {clientW}×{clientH} (Borderless)";
                WindowStyleInfo = _windowsApi.GetWindowStyleInfo(_currentWindowHandle);
            }

            StatusMessage = "⚡ Borderless mode applied! Window decorations removed.";
            DiagnosticInfo = message;

            // Check if this is Dark Ages with locked resolution
            if (message.Contains("Actual: 1286×989") || message.Contains("Actual: 1280×960"))
            {
                DiagnosticInfo += "\n\n⚠️ Dark Ages DirectDraw Resolution Lock Detected!\n" +
                                  "Window changed successfully, but game renders at fixed 1280×960.\n" +
                                  "To change rendering resolution, use dgVoodoo2 or DxWnd wrapper.\n" +
                                  "See NOTES.md for detailed solutions.";
            }
        }
        else
        {
            StatusMessage = "❌ Failed to apply borderless mode";
            DiagnosticInfo = message;
        }
    }

    [RelayCommand]
    private void RestoreWindowStyle()
    {
        if (!_windowsApi.IsValidWindow(_currentWindowHandle))
        {
            StatusMessage = "❌ No valid window selected. Click 'Check' first.";
            return;
        }

        var (success, message) = _windowsApi.RestoreWindowStyle(_currentWindowHandle);

        if (success)
        {
            // Refresh window info
            var windowInfo = _windowsApi.GetWindowInfo(_currentWindowHandle);
            if (windowInfo != null)
            {
                WindowX = windowInfo.X;
                WindowY = windowInfo.Y;
                WindowWidth = windowInfo.Width;
                WindowHeight = windowInfo.Height;
                WindowStyleInfo = _windowsApi.GetWindowStyleInfo(_currentWindowHandle);
            }

            StatusMessage = "✅ Window style restored with decorations";
            DiagnosticInfo = message;
        }
        else
        {
            StatusMessage = "❌ Failed to restore window style";
            DiagnosticInfo = message;
        }
    }
}
