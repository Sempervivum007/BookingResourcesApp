using Application.DTOs.Resources;
using Application.Interfaces;
using BookingResourcesApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ResourceService : IResourceService
    {
        private readonly AppDbContext _dbContext;

        public ResourceService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<ResourceResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Resources
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new ResourceResponse(
                    x.Id,
                    x.Name,
                    x.Type,
                    x.Capacity,
                    x.IsActive))
                .ToListAsync(cancellationToken);
        }

        public async Task<ResourceResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _dbContext.Resources
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ResourceResponse(
                    x.Id,
                    x.Name,
                    x.Type,
                    x.Capacity,
                    x.IsActive))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<ResourceResponse> CreateAsync(CreateResourceRequest request, CancellationToken cancellationToken)
        {
            var resource = new Resource(
                request.Name,
                request.Type,
                request.Capacity);

            _dbContext.Resources.Add(resource);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ResourceResponse(
                resource.Id,
                resource.Name,
                resource.Type,
                resource.Capacity,
                resource.IsActive);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateResourceRequest request,
            CancellationToken cancellationToken)
        {
            var resource = await _dbContext.Resources.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (resource is null)
                return false;

            resource.Update(
                request.Name,
                request.Type,
                request.Capacity,
                request.IsActive);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken)
        {
            var resource = await _dbContext.Resources.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (resource is null)
                return false;

            resource.Deactivate();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}