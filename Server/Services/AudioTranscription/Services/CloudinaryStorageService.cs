using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AudioTranscription.Services;

public sealed class CloudinaryStorageService(
    HttpClient httpClient,
    CloudinaryOptions options) : ICloudinaryStorage
{
    private const string ResourceType = "video";
    private const string AccessType = "authenticated";

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        CancellationToken cancellationToken)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var publicId = Guid.NewGuid().ToString("N");
        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["folder"] = options.Folder,
            ["public_id"] = publicId,
            ["timestamp"] = timestamp,
            ["type"] = AccessType
        };

        using var form = CreateSignedForm(parameters);
        var fileContent = new StreamContent(content);
        form.Add(fileContent, "file", fileName);

        using var response = await httpClient.PostAsync(
            GetEndpoint("upload"),
            form,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<UploadResponse>(
            responseStream,
            cancellationToken: cancellationToken);

        return !string.IsNullOrWhiteSpace(result?.PublicId)
            ? result.PublicId
            : throw new InvalidOperationException("Cloudinary returned no storage identifier.");
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["public_id"] = storageKey,
            ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ["type"] = AccessType
        };

        using var form = CreateSignedForm(parameters);
        using var response = await httpClient.PostAsync(
            GetEndpoint("destroy"),
            form,
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private string GetEndpoint(string action) =>
        $"https://api.cloudinary.com/v1_1/{Uri.EscapeDataString(options.CloudName)}/{ResourceType}/{action}";

    private MultipartFormDataContent CreateSignedForm(SortedDictionary<string, string> parameters)
    {
        var form = new MultipartFormDataContent();
        foreach (var (key, value) in parameters)
        {
            form.Add(new StringContent(value), key);
        }

        form.Add(new StringContent(options.ApiKey), "api_key");
        form.Add(new StringContent(Sign(parameters)), "signature");
        return form;
    }

    private string Sign(SortedDictionary<string, string> parameters)
    {
        var canonicalParameters = string.Join(
            "&",
            parameters.Select(parameter => $"{parameter.Key}={parameter.Value}"));
        var bytes = SHA1.HashData(Encoding.UTF8.GetBytes(canonicalParameters + options.ApiSecret));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private sealed record UploadResponse(
        [property: JsonPropertyName("public_id")] string? PublicId);
}
