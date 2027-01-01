
using ContractMonitor.Application.Interfaces;

namespace ContractMonitor.Application.Services;

public class CancelContractService
{
    private readonly IContractRepository _repository;

    public CancelContractService(IContractRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Guid contractId, string reason)
    {
        var contract = await _repository.GetByIdAsync(contractId);

        if (contract is null)
            throw new KeyNotFoundException(
                "Contract not found.");

        contract.Cancel(reason);

        await _repository.UpdateAsync(contract);
    }
}
