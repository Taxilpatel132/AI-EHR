namespace AI.EHR.Documents.Infrastructure.Storage;

public sealed class DocumentStorageOptions
{
    public const string SectionName = "DocumentStorage";

    public string RootPath { get; set; } = string.Empty;
}