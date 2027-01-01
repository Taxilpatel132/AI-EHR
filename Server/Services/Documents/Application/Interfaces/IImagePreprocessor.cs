using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IImagePreprocessor
{
    DocumentPageDto Process(
        DocumentPageDto page,
        ImagePreprocessingOptions options,
        CancellationToken cancellationToken = default
    );
}