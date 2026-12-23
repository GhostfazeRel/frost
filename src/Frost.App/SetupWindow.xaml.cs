using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Frost.Shell;

namespace Frost.App;

/// <summary>Setup mode. DialogResult true = "Run without installing"; anything else = exit.</summary>
public partial class SetupWindow : Window
{
    private bool _busy;

    public SetupWindow()
    {
        InitializeComponent();
        Closing += (_, e) => e.Cancel = _busy; // never quit halfway through copying Frost.exe
        ShowUpdating(false);
        PathBox.Text = Installer.Dir;
        // Reinstall/update: show what is actually there now.
        DefaultCheck.IsChecked = DefaultFileManager.IsEnabled();
        if (File.Exists(Installer.Exe))
        {
            StartMenuCheck.IsChecked = File.Exists(Installer.StartMenuLink);
            DesktopCheck.IsChecked = File.Exists(Installer.DesktopLink);
        }
        if (!Installer.IsUpdate) return;
        ShowUpdating(true);
        Loaded += async (_, _) => await InstallAsync();
    }

    /// <summary>Updates keep the current options, so only the title and a short note show. If one fails, the full window comes back to retry.</summary>
    private void ShowUpdating(bool updating)
    {
        TitleText.Text = Title = updating ? $"Updating Frost to {Installer.Version}\u2026" : $"Install Frost {Installer.Version}";
        UpdatingText.Visibility = updating ? Visibility.Visible : Visibility.Collapsed;
        Options.Visibility = updating ? Visibility.Collapsed : Visibility.Visible;
    }

    private async void Install_Click(object sender, RoutedEventArgs e) => await InstallAsync();

    private async Task InstallAsync()
    {
        IsEnabled = false; // also blocks Esc/Cancel while copying
        _busy = true;
        Mouse.OverrideCursor = Cursors.Wait;
        try
        {
            var upgrading = await Task.Run(Installer.CopySelf);
            Installer.Register(upgrading, StartMenuCheck.IsChecked == true, DesktopCheck.IsChecked == true, DefaultCheck.IsChecked == true);
        }
        catch (Exception ex)
        {
            Mouse.OverrideCursor = null;
            IsEnabled = true;
            _busy = false;
            ShowUpdating(false);
            DialogWindow.Show(this, "Couldn't install Frost", ex.Message, new[] { "OK" }, null, out _);
            return;
        }
        Mouse.OverrideCursor = null;
        _busy = false;
        if (LaunchCheck.IsChecked == true)
            try { Process.Start(new ProcessStartInfo(Installer.Exe) { UseShellExecute = false }); } catch { }
        DialogResult = false;
    }

    private void Run_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    private void Drag_Down(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not System.Windows.Controls.Primitives.ButtonBase) try { DragMove(); } catch { }
    }
}
