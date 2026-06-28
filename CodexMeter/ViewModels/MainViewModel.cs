using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CodexMeter.Models;
using CodexMeter.Services;

namespace CodexMeter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ApiClient _apiClient;
    private readonly SettingsService _settingsService;
    private SettingsData _settings;

    // --- Observable properties ---

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private UsageResponse? _usage;

    [ObservableProperty]
    private RateLimitResetResponse? _resetCredits;

    [ObservableProperty]
    private DateTime? _lastUpdated;

    [ObservableProperty]
    private int? _availableCount;

    [ObservableProperty]
    private MeterStyle _meterStyle = MeterStyle.Circular;

    [ObservableProperty]
    private bool _showSparkUsage = true;

    [ObservableProperty]
    private bool _autoRefreshEnabled = true;

    [ObservableProperty]
    private int _refreshIntervalSeconds = 60;

    [ObservableProperty]
    private int _tintIndex;

    [ObservableProperty]
    private bool _alwaysOnTop = true;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _planType;

    [ObservableProperty]
    private string _weeklyResetText = "Weekly reset unavailable";

    [ObservableProperty]
    private string _freshnessText = "";

    public ObservableCollection<UsageGaugeData> CodexGauges { get; } = new();
    public ObservableCollection<UsageGaugeData> SparkGauges { get; } = new();
    public ObservableCollection<UsageGaugeData> AllGauges { get; } = new();
    public ObservableCollection<CreditRow> CreditRows { get; } = new();

    public WidgetTint CurrentTint => WidgetTint.All[TintIndex % WidgetTint.All.Count];

    public SolidColorBrush TintPrimaryBrush => new(CurrentTint.Primary);
    public SolidColorBrush TintSecondaryBrush => new(CurrentTint.Secondary);
    public SolidColorBrush TintGlowBrush => new(CurrentTint.Glow);

    public bool HasVisibleData => Usage != null || AvailableCount != null || CreditRows.Count > 0;
    public bool ShowUnavailableState => !HasVisibleData && !IsLoading && HasError;

    // --- Constructors ---

    public MainViewModel()
    {
        _apiClient = new ApiClient(new AuthService());
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();
        ApplySettings(_settings);
    }

    public MainViewModel(ApiClient apiClient, SettingsService settingsService)
    {
        _apiClient = apiClient;
        _settingsService = settingsService;
        _settings = _settingsService.Load();
        ApplySettings(_settings);
    }

    // --- Commands ---

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        HasError = false;
        ErrorMessage = null;
        StatusMessage = "Refreshing...";

        try
        {
            var usageTask = _apiClient.GetUsageAsync();
            var creditsTask = _apiClient.GetRateLimitResetCreditsAsync();

            UsageResponse? usageResult = null;
            RateLimitResetResponse? creditsResult = null;
            string? usageError = null;
            string? creditsError = null;

            try { usageResult = await usageTask; }
            catch (Exception ex) { usageError = ex.Message; }

            try { creditsResult = await creditsTask; }
            catch (Exception ex) { creditsError = ex.Message; }

            if (usageResult != null)
            {
                Usage = usageResult;
                PlanType = usageResult.PlanType;
                RebuildGauges(usageResult);
                UpdateWeeklyResetText(usageResult);
            }

            if (creditsResult != null)
            {
                ResetCredits = creditsResult;
                RebuildCreditRows(creditsResult);
            }

            // Determine available count from best source
            if (usageResult?.RateLimitResetCredits?.AvailableCount is int usageCount)
            {
                AvailableCount = usageCount;
            }
            else if (creditsResult != null)
            {
                AvailableCount = creditsResult.AvailableCount;
            }

            LastUpdated = DateTime.Now;

            if (usageError != null && creditsError != null)
            {
                HasError = true;
                ErrorMessage = usageError;
                StatusMessage = $"Error: {usageError}";
            }
            else if (usageError != null || creditsError != null)
            {
                var partialError = usageError ?? creditsError;
                StatusMessage = $"Partial update {DateTime.Now:t} — {partialError}";
            }
            else
            {
                StatusMessage = $"Updated {DateTime.Now:t}";
            }

            UpdateFreshnessText();
            OnPropertyChanged(nameof(HasVisibleData));
            OnPropertyChanged(nameof(ShowUnavailableState));
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = ex.Message;
            StatusMessage = $"Error: {ex.Message}";
            OnPropertyChanged(nameof(ShowUnavailableState));
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void CycleTint()
    {
        TintIndex = (TintIndex + 1) % WidgetTint.All.Count;
        _settings.TintIndex = TintIndex;
        _settingsService.Save(_settings);

        OnPropertyChanged(nameof(CurrentTint));
        OnPropertyChanged(nameof(TintPrimaryBrush));
        OnPropertyChanged(nameof(TintSecondaryBrush));
        OnPropertyChanged(nameof(TintGlowBrush));
    }

    public void SaveSettings()
    {
        _settings.TintIndex = TintIndex;
        _settings.AutoRefreshEnabled = AutoRefreshEnabled;
        _settings.RefreshIntervalSeconds = RefreshIntervalSeconds;
        _settings.ShowSparkUsage = ShowSparkUsage;
        _settings.MeterStyleName = MeterStyle.ToString();
        _settings.AlwaysOnTop = AlwaysOnTop;
        _settingsService.Save(_settings);
    }

    // --- Private methods ---

    private void ApplySettings(SettingsData settings)
    {
        TintIndex = settings.TintIndex;
        AutoRefreshEnabled = settings.AutoRefreshEnabled;
        RefreshIntervalSeconds = settings.RefreshIntervalSeconds;
        ShowSparkUsage = settings.ShowSparkUsage;
        AlwaysOnTop = settings.AlwaysOnTop;
        if (Enum.TryParse<MeterStyle>(settings.MeterStyleName, out var style))
            MeterStyle = style;
    }

    private void RebuildGauges(UsageResponse usage)
    {
        CodexGauges.Clear();
        SparkGauges.Clear();
        AllGauges.Clear();

        if (usage.RateLimit?.PrimaryWindow is UsageWindow primary)
        {
            CodexGauges.Add(new UsageGaugeData
            {
                Id = "codex-primary",
                Title = GetDurationTitle(primary.LimitWindowSeconds),
                Subtitle = "Codex",
                Percent = primary.RemainingPercent,
                ResetAt = primary.ResetAt
            });
        }

        if (usage.RateLimit?.SecondaryWindow is UsageWindow secondary)
        {
            CodexGauges.Add(new UsageGaugeData
            {
                Id = "codex-weekly",
                Title = "Weekly",
                Subtitle = "Codex",
                Percent = secondary.RemainingPercent,
                ResetAt = secondary.ResetAt
            });
        }

        if (ShowSparkUsage)
        {
            var sparkLimit = usage.AdditionalRateLimits?
                .FirstOrDefault(a => a.MeteredFeature == "codex_bengalfox" || a.DisplayName == "Codex-Spark");

            if (sparkLimit?.RateLimit?.PrimaryWindow is UsageWindow sparkPrimary)
            {
                SparkGauges.Add(new UsageGaugeData
                {
                    Id = "codex-spark",
                    Title = "Spark",
                    Subtitle = "5h limit",
                    Percent = sparkPrimary.RemainingPercent,
                    ResetAt = sparkPrimary.ResetAt
                });
            }

            if (sparkLimit?.RateLimit?.SecondaryWindow is UsageWindow sparkWeekly)
            {
                SparkGauges.Add(new UsageGaugeData
                {
                    Id = "codex-spark-weekly",
                    Title = "Spark Weekly",
                    Subtitle = "limit",
                    Percent = sparkWeekly.RemainingPercent,
                    ResetAt = sparkWeekly.ResetAt
                });
            }
        }

        foreach (var g in CodexGauges) AllGauges.Add(g);
        foreach (var g in SparkGauges) AllGauges.Add(g);
    }

    private void RebuildCreditRows(RateLimitResetResponse response)
    {
        CreditRows.Clear();
        if (response.Credits == null) return;

        var sorted = response.Credits.OrderBy(c => c.ExpiresAt).ToList();
        for (int i = 0; i < sorted.Count; i++)
        {
            var credit = sorted[i];
            CreditRows.Add(new CreditRow
            {
                Index = i + 1,
                Id = credit.Id,
                StatusTitle = credit.StatusTitle,
                IsAvailable = credit.IsAvailable,
                GrantedAt = credit.GrantedAt,
                ExpiresAt = credit.ExpiresAt
            });
        }
    }

    private void UpdateWeeklyResetText(UsageResponse usage)
    {
        var resetAt = usage.RateLimit?.SecondaryWindow?.ResetAt;
        if (resetAt.HasValue)
        {
            WeeklyResetText = $"Codex weekly reset: {resetAt.Value:MMM d, h:mm tt}";
        }
        else
        {
            WeeklyResetText = "Weekly reset unavailable";
        }
    }

    private void UpdateFreshnessText()
    {
        var percentText = CodexGauges.FirstOrDefault()?.ClampedPercent is int p
            ? $"{p}% remaining"
            : "Usage data available";

        var timeText = LastUpdated.HasValue
            ? $"Updated {LastUpdated.Value:t}"
            : "Not updated yet";

        FreshnessText = $"{percentText} — {timeText}";
    }

    private static string GetDurationTitle(int limitWindowSeconds)
    {
        if (limitWindowSeconds >= 604_800) return "Weekly";
        if (limitWindowSeconds >= 86_400) return $"{limitWindowSeconds / 86_400}d";
        return $"{Math.Max(1, limitWindowSeconds / 3_600)}h";
    }
}

public class CreditRow
{
    public int Index { get; set; }
    public string Id { get; set; } = "";
    public string StatusTitle { get; set; } = "";
    public bool IsAvailable { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public string GrantedText => $"Granted {GrantedAt:MMM d, h:mm tt}";
    public string ExpiresText => $"Expires {ExpiresAt:MMM d, h:mm tt}";
}
