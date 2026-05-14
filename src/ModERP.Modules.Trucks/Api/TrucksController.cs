using Microsoft.AspNetCore.Mvc;
using ModERP.Modules.Trucks.Application.Dtos;
using ModERP.Modules.Trucks.Application.Services;
using ModERP.Shared.Pagination;

namespace ModERP.Modules.Trucks.Api;

[ApiController]
[Route("api/trucks")]
public sealed class TrucksController : ControllerBase
{
    private readonly ITruckService _service;

    public TrucksController(ITruckService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<TruckResponse>> Create(CreateTruckRequest request, CancellationToken ct)
    {
        var truck = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = truck.Id }, truck);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TruckResponse>> Get(Guid id, CancellationToken ct)
    {
        var truck = await _service.GetAsync(id, ct);
        return truck is null ? NotFound() : Ok(truck);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TruckResponse>>> Query([FromQuery] TruckQuery query, CancellationToken ct)
        => Ok(await _service.QueryAsync(query, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TruckResponse>> Update(Guid id, UpdateTruckRequest request, CancellationToken ct)
    {
        var truck = await _service.UpdateAsync(id, request, ct);
        return truck is null ? NotFound() : Ok(truck);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => await _service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
