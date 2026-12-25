using System.Security.Cryptography;
using System.Text.Json;
using Google.Apis.Auth;
using Microsoft.AspNetCore.WebUtilities;

namespace Authentication.Services;

public sealed record GoogleIdentity(string Subject, string Email, string? GivenName, string? FamilyName);

public sealed class GoogleOAuthException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public interface IGoogleOAuthService
{
    string CreateAuthorizationUrl(HttpContext context);
    Task<GoogleIdentity> CompleteAsync(HttpContext context, string? code, string? state, CancellationToken cancellationToken);
}

public sealed class GoogleOAuthService(IConfiguration configuration, IHttpClientFactory httpClientFactory) : IGoogleOAuthService
{
    private const string StateCookieName = "auth.google.state";
    private const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";

    public string CreateAuthorizationUrl(HttpContext context)
    {
        var clientId = RequiredSetting("GOOGLE_CLIENT_ID");
        _ = RequiredSetting("GOOGLE_CLIENT_SECRET");
        var redirectUri = RequiredSetting("GOOGLE_REDIRECT_URI");
        // The one-time state value binds the callback to the browser that started sign-in.
        var state = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        context.Response.Cookies.Append(StateCookieName, state, new CookieOptions
        {
            HttpOnly = true,
            Secure = context.Request.IsHttps ||
                context.Request.Headers["X-Forwarded-Proto"].ToString().Equals("https", StringComparison.OrdinalIgnoreCase),
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromMinutes(5),
            Path = "/api/auth/google/callback"
        });

        return QueryHelpers.AddQueryString(AuthorizationEndpoint, new Dictionary<string, string?>
        {
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["response_type"] = "code",
            ["scope"] = "openid email profile",
            ["state"] = state
        });
    }

    public async Task<GoogleIdentity> CompleteAsync(
        HttpContext context,
        string? code,
        string? state,
        CancellationToken cancellationToken)
    {
        var expectedState = context.Request.Cookies[StateCookieName];
        context.Response.Cookies.Delete(StateCookieName, new CookieOptions { Path = "/api/auth/google/callback" });
        // Fixed-time comparison prevents leaking whether a guessed state matches.
        if (string.IsNullOrWhiteSpace(expectedState) || string.IsNullOrWhiteSpace(state) ||
            !CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(expectedState)),
                SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(state))))
        {
            throw new GoogleOAuthException("The Google sign-in state is invalid or expired.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new GoogleOAuthException("Google did not return an authorization code.");
        }

        var clientId = RequiredSetting("GOOGLE_CLIENT_ID");
        var clientSecret = RequiredSetting("GOOGLE_CLIENT_SECRET");
        var redirectUri = RequiredSetting("GOOGLE_REDIRECT_URI");
        try
        {
            using var response = await httpClientFactory.CreateClient().PostAsync(
                TokenEndpoint,
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["code"] = code,
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["redirect_uri"] = redirectUri,
                    ["grant_type"] = "authorization_code"
                }),
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new GoogleOAuthException("Google could not verify the sign-in.");
            }

            await using var content = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);
            if (!document.RootElement.TryGetProperty("id_token", out var idTokenElement))
            {
                throw new GoogleOAuthException("Google did not return a valid identity token.");
            }

            var payload = await GoogleJsonWebSignature.ValidateAsync(
                idTokenElement.GetString(),
                new GoogleJsonWebSignature.ValidationSettings { Audience = [clientId] });
            if (string.IsNullOrWhiteSpace(payload.Subject) || string.IsNullOrWhiteSpace(payload.Email) || !payload.EmailVerified)
            {
                throw new GoogleOAuthException("Google did not provide a verified email address.");
            }

            return new GoogleIdentity(payload.Subject, payload.Email, payload.GivenName, payload.FamilyName);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidOperationException or InvalidJwtException)
        {
            throw new GoogleOAuthException("Google sign-in could not be completed.");
        }
    }

    private string RequiredSetting(string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value) || value.StartsWith("your-google-", StringComparison.OrdinalIgnoreCase))
        {
            throw new GoogleOAuthException("Google OAuth is not configured.", StatusCodes.Status503ServiceUnavailable);
        }

        return value;
    }
}
