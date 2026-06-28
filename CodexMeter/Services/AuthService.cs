using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CodexMeter.Services;

public class AuthService
{
    private class CodexAuthFile
    {
        [JsonPropertyName("tokens")]
        public CodexTokens? Tokens { get; set; }
    }

    private class CodexTokens
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
    }

    public async Task<string> GetAccessTokenAsync()
    {
        string homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string authFilePath = Path.Combine(homePath, ".codex", "auth.json");

        if (!File.Exists(authFilePath))
        {
            throw new FileNotFoundException("No local Codex auth file was found. Sign in to Codex on this PC, then refresh.", authFilePath);
        }

        using var stream = File.OpenRead(authFilePath);
        var authFile = await JsonSerializer.DeserializeAsync<CodexAuthFile>(stream);

        var token = authFile?.Tokens?.AccessToken?.Trim();

        if (string.IsNullOrEmpty(token))
        {
            throw new InvalidOperationException("The Codex auth file does not contain an access token. Refresh your Codex sign-in, then try again.");
        }

        return token;
    }
}
