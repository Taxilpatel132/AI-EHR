using AudioTranscription.Models;
using CloudinaryDotNet;

namespace AudioTranscription.Services;

public sealed class CloudinaryService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration configuration)
    {
        static string Required(IConfiguration config, string key) =>
            !string.IsNullOrWhiteSpace(config[key])
                ? config[key]!
                : throw new InvalidOperationException($"{key} must be set in the environment or .env file.");

        _cloudinary = new Cloudinary(new Account(
            Required(configuration, "CLOUDINARY_CLOUD_NAME"),
            Required(configuration, "CLOUDINARY_API_KEY"),
            Required(configuration, "CLOUDINARY_API_SECRET")));
    }

    public UploadSignatureResponse GetUploadSignature(Guid encounterId)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var folder = $"encounters/{encounterId}";

        var parameters = new SortedDictionary<string, object>
        {
            { "timestamp", timestamp },
            { "folder", folder }
        };

        var signature = _cloudinary.Api.SignParameters(parameters);
        var apiKey = _cloudinary.Api.Account.ApiKey;
        var cloudName = _cloudinary.Api.Account.Cloud;

        return new UploadSignatureResponse(
            Signature: signature,
            Timestamp: timestamp,
            ApiKey: apiKey,
            CloudName: cloudName
        );
    }
}