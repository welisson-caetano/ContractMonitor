
using ContractMonitor.Application.Interfaces;
using ContractMonitor.Application.Contracts;

namespace ContractMonitor.Application.Services;

public class UpdateContractService
{
    private readonly IContractRepository _repository;

    public UpdateContractService(IContractRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> ExecuteAsync(
        Guid id,
        UpdateContractRequest request)
    {
        var contract = await _repository.GetByIdAsync(id);

        if (contract is null)
            return false;

        contract.Update(
            request.Name,
            request.StartDate,
            request.EndDate,
            request.Value);

        await _repository.UpdateAsync(contract);

        return true;
    }
}
