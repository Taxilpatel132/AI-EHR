namespace AudioTranscription.Services;

public sealed record CloudinaryOptions(
    string CloudName,
    string ApiKey,
    string ApiSecret,
    string Folder)
{
    public static CloudinaryOptions FromConfiguration(IConfiguration configuration)
    {
        static string Required(IConfiguration config, string key) =>
            !string.IsNullOrWhiteSpace(config[key])
                ? config[key]!
                : throw new InvalidOperationException($"{key} must be set in the environment or .env file.");

        return new CloudinaryOptions(
            Required(configuration, "CLOUDINARY_CLOUD_NAME"),
            Required(configuration, "CLOUDINARY_API_KEY"),
            Required(configuration, "CLOUDINARY_API_SECRET"),
            configuration["CLOUDINARY_FOLDER"] ?? "audio-transcriptions");
    }
}
