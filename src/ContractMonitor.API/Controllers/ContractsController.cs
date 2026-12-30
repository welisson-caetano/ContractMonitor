
using Microsoft.AspNetCore.Mvc;
using ContractMonitor.Application.Services;
using ContractMonitor.Application.Contracts;

namespace ContractMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly CreateContractService _createService;
    private readonly GetContractByIdService _getService;
    private readonly GetContractsService _getContractsService;
    private readonly UpdateContractService _updateContractService;

    public ContractsController(
        CreateContractService createService,
        GetContractByIdService getService,
       GetContractsService getContractsService,
       UpdateContractService updateContractService)
    {
        _createService = createService;
        _getService = getService;
        _getContractsService = getContractsService;
        _updateContractService = updateContractService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateContractRequest request)
    {
        var contract = await _createService.ExecuteAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = contract.Id },
            contract);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var contract = await _getService.ExecuteAsync(id);

        if (contract is null)
            return NotFound();

        return Ok(contract);
    }


    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1)
        {
            return BadRequest(new
            {
                error = "O número da página deve ser maior que zero."
            });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                error = "O tamanho da página deve estar entre 1 e 100."
            });
        }

        var result = await _getContractsService.ExecuteAsync(
            page,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            (double)result.TotalCount / pageSize);

        return Ok(new
        {
            items = result.Items,
            page,
            pageSize,
            totalCount = result.TotalCount,
            totalPages
        });
    }


    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateContractRequest request)
    {
        var updated = await _updateContractService.ExecuteAsync(
            id,
            request);

        if (!updated)
            return NotFound(new
            {
                error = "Contrato não encontrado."
            });

        return NoContent();
    }

}
