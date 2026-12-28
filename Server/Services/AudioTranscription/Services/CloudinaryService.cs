using AudioTranscription.Models;
using CloudinaryDotNet;

namespace AudioTranscription.Services;

public sealed class CloudinaryService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration configuration)
    {
        var cloudinaryUrl = configuration["CLOUDINARY_URL"]
            ?? throw new InvalidOperationException("CLOUDINARY_URL must be set.");

        _cloudinary = new(cloudinaryUrl);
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