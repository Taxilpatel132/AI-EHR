
using AINotes.Models;

namespace AINotes.Interfaces;

public interface ISourceReferenceRepository
{
    Task<SourceReference?> GetByIdAsync(Guid sourceReferenceId);

    Task<List<SourceReference>> GetByVersionIdAsync(Guid versionId);

    Task AddRangeAsync(List<SourceReference> sourceReferences);

    Task DeleteByVersionIdAsync(Guid versionId);
}
