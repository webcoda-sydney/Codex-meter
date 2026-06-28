using System;
using System.Windows;
using System.Windows.Threading;
using Hardcodet.Wpf.TaskbarNotification;
using CodexMeter.Services;
using CodexMeter.ViewModels;
using CodexMeter.Views;
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Input;

namespace CodexMeter;

public partial class App : Application
{
    private TaskbarIcon? _notifyIcon;
    private MainWindow? _mainWindow;
    private SettingsWindow? _settingsWindow;
    private MainViewModel? _mainViewModel;
    private DispatcherTimer? _refreshTimer;
    private SettingsService? _settingsService;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Initialize Services
        var authService = new AuthService();
        var apiClient = new ApiClient(authService);
        _settingsService = new SettingsService();
        var settings = _settingsService.Load();

        // Initialize ViewModels
        _mainViewModel = new MainViewModel(apiClient, _settingsService);

        // Initialize MainWindow
        _mainWindow = new MainWindow(_mainViewModel);

        // Setup System Tray Icon
        _notifyIcon = new TaskbarIcon
        {
            Icon = SystemIcons.Information, // Placeholder icon
            ToolTipText = "Codex Meter",
            LeftClickCommand = new RelayCommand(ToggleMainWindow)
        };

        // Setup Context Menu
        var contextMenu = new ContextMenu();
        
        var refreshItem = new MenuItem { Header = "Refresh Now" };
        refreshItem.Click += async (s, args) => await _mainViewModel.RefreshAsync();
        
        var toggleItem = new MenuItem { Header = "Show/Hide" };
        toggleItem.Click += (s, args) => ToggleMainWindow();
        
        var resetPosItem = new MenuItem { Header = "Reset Position" };
        resetPosItem.Click += (s, args) => _mainWindow.ResetPosition();

        var settingsItem = new MenuItem { Header = "Settings" };
        settingsItem.Click += (s, args) => ShowSettings();

        var quitItem = new MenuItem { Header = "Quit" };
        quitItem.Click += (s, args) => Shutdown();

        contextMenu.Items.Add(refreshItem);
        contextMenu.Items.Add(toggleItem);
        contextMenu.Items.Add(resetPosItem);
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(settingsItem);
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(quitItem);

        _notifyIcon.ContextMenu = contextMenu;

        // Setup Auto-Refresh Timer
        _refreshTimer = new DispatcherTimer();
        _refreshTimer.Tick += async (s, args) =>
        {
            if (_mainViewModel.AutoRefreshEnabled)
            {
                await _mainViewModel.RefreshAsync();
            }
            // Update interval in case it changed
            _refreshTimer.Interval = TimeSpan.FromSeconds(_mainViewModel.RefreshIntervalSeconds);
        };
        _refreshTimer.Interval = TimeSpan.FromSeconds(_mainViewModel.RefreshIntervalSeconds);
        _refreshTimer.Start();

        // Initial Refresh and Show
        _ = _mainViewModel.RefreshAsync();
        _mainWindow.Show();
    }

    private void ToggleMainWindow()
    {
        if (_mainWindow == null) return;

        if (_mainWindow.IsVisible)
        {
            if (_mainWindow.WindowState == WindowState.Minimized)
            {
                _mainWindow.WindowState = WindowState.Normal;
                _mainWindow.Activate();
            }
            else
            {
                _mainWindow.Hide();
            }
        }
        else
        {
            _mainWindow.Show();
            if (_mainWindow.WindowState == WindowState.Minimized)
            {
                _mainWindow.WindowState = WindowState.Normal;
            }
            _mainWindow.Activate();
        }
    }

    private void ShowSettings()
    {
        if (_settingsWindow != null && _settingsWindow.IsLoaded)
        {
            _settingsWindow.Activate();
            return;
        }

        if (_mainViewModel == null || _settingsService == null) return;

        var settingsViewModel = new SettingsViewModel(_mainViewModel, _settingsService);
        _settingsWindow = new SettingsWindow(settingsViewModel);
        _settingsWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _notifyIcon?.Dispose();
        base.OnExit(e);
    }
}

// Simple implementation of ICommand for the NotifyIcon
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    public RelayCommand(Action execute) => _execute = execute;
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute();
}
