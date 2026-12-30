using ContractMonitor.Application.Contracts;
using ContractMonitor.Application.Interfaces;
using ContractMonitor.Domain.Entities;

namespace ContractMonitor.Application.Services;

public class CreateContractService
{
    private readonly IContractRepository _repository;

    public CreateContractService(IContractRepository repository)
    {
        _repository = repository;
    }

    public async Task<Contract> ExecuteAsync(CreateContractRequest request)
    {
        var contract = new Contract(
            request.Name,
            request.StartDate,
            request.EndDate,
            request.Value
        );

        await _repository.AddAsync(contract);

        return contract;
    }
}