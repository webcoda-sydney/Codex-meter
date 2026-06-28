using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace CodexMeter.Models;

public class RateLimitResetResponse
{
    [JsonPropertyName("available_count")]
    public int? AvailableCountRaw { get; set; }

    [JsonPropertyName("credits")]
    public List<RateLimitResetCredit>? Credits { get; set; }

    [JsonIgnore]
    public int AvailableCount => AvailableCountRaw ?? (Credits?.Count(c => c.IsAvailable) ?? 0);
}

public class RateLimitResetCredit
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("reset_type")]
    public string ResetType { get; set; } = "rate_limit_reset";

    [JsonPropertyName("status")]
    public string Status { get; set; } = "unknown";

    [JsonPropertyName("granted_at")]
    public DateTime GrantedAt { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTime ExpiresAt { get; set; }

    [JsonPropertyName("redeemed_at")]
    public DateTime? RedeemedAt { get; set; }

    [JsonIgnore]
    public bool IsAvailable => Status == "available" && RedeemedAt == null;

    [JsonIgnore]
    public string StatusTitle
    {
        get
        {
            if (IsAvailable) return "Available";
            var parts = Status.Split('_');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                {
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1);
                }
            }
            return string.Join(" ", parts);
        }
    }
}
