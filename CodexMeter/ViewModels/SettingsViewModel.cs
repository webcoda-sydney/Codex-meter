using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CodexMeter.Models;
using CodexMeter.Services;

namespace CodexMeter.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly MainViewModel _mainViewModel;
    private readonly SettingsService _settingsService;

    [ObservableProperty]
    private bool _autoRefreshEnabled;

    [ObservableProperty]
    private int _refreshIntervalSeconds;

    [ObservableProperty]
    private bool _showSparkUsage;

    [ObservableProperty]
    private MeterStyle _meterStyle;

    [ObservableProperty]
    private bool _alwaysOnTop;

    [ObservableProperty]
    private bool _launchAtStartup;

    [ObservableProperty]
    private string _lastUpdatedText = "Not updated yet";

    public List<RefreshIntervalOption> RefreshIntervals { get; } = new()
    {
        new(30, "30 seconds"),
        new(60, "1 minute"),
        new(120, "2 minutes"),
        new(300, "5 minutes")
    };

    public List<MeterStyleOption> MeterStyles { get; } = new()
    {
        new(MeterStyle.Circular, "Circular"),
        new(MeterStyle.Horizontal, "Bars"),
        new(MeterStyle.Battery, "Battery")
    };

    public SettingsViewModel(MainViewModel mainViewModel, SettingsService settingsService)
    {
        _mainViewModel = mainViewModel;
        _settingsService = settingsService;

        LoadFromMainViewModel();
    }

    private void LoadFromMainViewModel()
    {
        AutoRefreshEnabled = _mainViewModel.AutoRefreshEnabled;
        RefreshIntervalSeconds = _mainViewModel.RefreshIntervalSeconds;
        ShowSparkUsage = _mainViewModel.ShowSparkUsage;
        MeterStyle = _mainViewModel.MeterStyle;
        AlwaysOnTop = _mainViewModel.AlwaysOnTop;

        var settings = _settingsService.Load();
        LaunchAtStartup = settings.LaunchAtStartup;

        UpdateLastUpdatedText();
    }

    [RelayCommand]
    public void Save()
    {
        _mainViewModel.AutoRefreshEnabled = AutoRefreshEnabled;
        _mainViewModel.RefreshIntervalSeconds = RefreshIntervalSeconds;
        _mainViewModel.ShowSparkUsage = ShowSparkUsage;
        _mainViewModel.MeterStyle = MeterStyle;
        _mainViewModel.AlwaysOnTop = AlwaysOnTop;
        _mainViewModel.SaveSettings();

        var settings = _settingsService.Load();
        settings.LaunchAtStartup = LaunchAtStartup;
        _settingsService.Save(settings);

        UpdateStartupShortcut();
    }

    [RelayCommand]
    public async System.Threading.Tasks.Task RefreshAsync()
    {
        await _mainViewModel.RefreshAsync();
        UpdateLastUpdatedText();
    }

    private void UpdateLastUpdatedText()
    {
        LastUpdatedText = _mainViewModel.LastUpdated.HasValue
            ? $"Updated {_mainViewModel.LastUpdated.Value:t}"
            : "Not updated yet";
    }

    private void UpdateStartupShortcut()
    {
        // Launch at startup via Startup folder shortcut
        try
        {
            string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            string shortcutPath = System.IO.Path.Combine(startupFolder, "Codex Meter.lnk");

            if (LaunchAtStartup)
            {
                // Create a simple .url file as a lightweight startup entry
                string exePath = Environment.ProcessPath ?? System.Reflection.Assembly.GetExecutingAssembly().Location;
                string urlContent = $"[InternetShortcut]\nURL=file:///{exePath.Replace('\\', '/')}\n";

                // Use a .lnk-like approach with a batch redirect
                string batPath = System.IO.Path.Combine(startupFolder, "CodexMeter.bat");
                System.IO.File.WriteAllText(batPath, $"@echo off\nstart \"\" \"{exePath}\"");
            }
            else
            {
                string batPath = System.IO.Path.Combine(startupFolder, "CodexMeter.bat");
                if (System.IO.File.Exists(batPath))
                    System.IO.File.Delete(batPath);
                if (System.IO.File.Exists(shortcutPath))
                    System.IO.File.Delete(shortcutPath);
            }
        }
        catch
        {
            // Silently handle startup shortcut errors
        }
    }
}

public record RefreshIntervalOption(int Seconds, string Label);
public record MeterStyleOption(MeterStyle Style, string Label);
