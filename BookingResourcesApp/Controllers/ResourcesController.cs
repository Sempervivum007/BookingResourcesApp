using Application.DTOs.Resources;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingResourcesAPI.Controllers
{
    [ApiController]
    [Route("api/resources")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourcesController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<ResourceResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var resources = await _resourceService.GetAllAsync(cancellationToken);

            return Ok(resources);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ResourceResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var resource = await _resourceService.GetByIdAsync(id, cancellationToken);

            if (resource is null)
                return NotFound();

            return Ok(resource);
        }

        [HttpPost]
        public async Task<ActionResult<ResourceResponse>> Create(CreateResourceRequest request, CancellationToken cancellationToken)
        {
            var resource = await _resourceService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = resource.Id }, resource);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateResourceRequest request, CancellationToken cancellationToken)
        {
            var updated = await _resourceService.UpdateAsync(id, request, cancellationToken);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deactivated = await _resourceService.DeactivateAsync(id, cancellationToken);

            if (!deactivated)
                return NotFound();

            return NoContent();
        }
    }
}
