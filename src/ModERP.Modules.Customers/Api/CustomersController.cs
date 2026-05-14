using Microsoft.AspNetCore.Mvc;
using ModERP.Modules.Customers.Application.Dtos;
using ModERP.Modules.Customers.Application.Services;

namespace ModERP.Modules.Customers.Api;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service) => _service = service;


    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> Get(Guid id, CancellationToken ct)
    {
        var customer = await _service.GetAsync(id, ct);
        return customer is null ? NotFound() : Ok(customer);
    }
}
