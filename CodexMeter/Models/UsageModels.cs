using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CodexMeter.Models;

public class UsageResponse
{
    [JsonPropertyName("plan_type")]
    public string? PlanType { get; set; }

    [JsonPropertyName("rate_limit")]
    public UsageRateLimit? RateLimit { get; set; }

    [JsonPropertyName("additional_rate_limits")]
    public List<AdditionalUsageRateLimit>? AdditionalRateLimits { get; set; }

    [JsonPropertyName("rate_limit_reset_credits")]
    public ResetCreditCount? RateLimitResetCredits { get; set; }
}

public class UsageRateLimit
{
    [JsonPropertyName("allowed")]
    public bool Allowed { get; set; }

    [JsonPropertyName("limit_reached")]
    public bool LimitReached { get; set; }

    [JsonPropertyName("primary_window")]
    public UsageWindow? PrimaryWindow { get; set; }

    [JsonPropertyName("secondary_window")]
    public UsageWindow? SecondaryWindow { get; set; }
}

public class AdditionalUsageRateLimit
{
    [JsonPropertyName("metered_feature")]
    public string MeteredFeature { get; set; } = string.Empty;

    [JsonPropertyName("rate_limit")]
    public UsageRateLimit RateLimit { get; set; } = new UsageRateLimit();

    public string DisplayName
    {
        get
        {
            if (MeteredFeature == "codex_bengalfox") return "Codex-Spark";
            return MeteredFeature.Replace("codex_", "").Replace("_", " ");
        }
    }
}

public class UsageWindow
{
    [JsonPropertyName("used_percent")]
    public int UsedPercent { get; set; }

    [JsonPropertyName("limit_window_seconds")]
    public int LimitWindowSeconds { get; set; }

    [JsonPropertyName("reset_after_seconds")]
    public int ResetAfterSeconds { get; set; }

    [JsonPropertyName("reset_at")]
    public object? ResetAtRaw { get; set; } // Can be Double or String in JSON

    [JsonIgnore]
    public int RemainingPercent => Math.Max(0, Math.Min(100, 100 - UsedPercent));

    [JsonIgnore]
    public DateTime? ResetAt
    {
        get
        {
            if (ResetAtRaw is System.Text.Json.JsonElement element)
            {
                if (element.ValueKind == System.Text.Json.JsonValueKind.Number && element.TryGetDouble(out double timestamp))
                {
                    return DateTimeOffset.FromUnixTimeSeconds((long)timestamp).UtcDateTime;
                }
                if (element.ValueKind == System.Text.Json.JsonValueKind.String && DateTime.TryParse(element.GetString(), out DateTime date))
                {
                    return date;
                }
            }
            return null;
        }
    }
}

public class ResetCreditCount
{
    [JsonPropertyName("available_count")]
    public int AvailableCount { get; set; }
}
