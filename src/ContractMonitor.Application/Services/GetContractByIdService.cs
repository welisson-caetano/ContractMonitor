using ContractMonitor.Application.Interfaces;
using ContractMonitor.Domain.Entities;

namespace ContractMonitor.Application.Services;

public class GetContractByIdService
{
    private readonly IContractRepository _repository;

    public GetContractByIdService(IContractRepository repository)
    {
        _repository = repository;
    }

    public async Task<Contract?> ExecuteAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }
}