using Application.DTOs.Resources;

namespace Application.Interfaces
{
    public interface IResourceService
    {
        Task<IReadOnlyCollection<ResourceResponse>> GetAllAsync(CancellationToken cancellationToken);

        Task<ResourceResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<ResourceResponse> CreateAsync(CreateResourceRequest request, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid id, UpdateResourceRequest request, CancellationToken cancellationToken);

        Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken);
    }
}