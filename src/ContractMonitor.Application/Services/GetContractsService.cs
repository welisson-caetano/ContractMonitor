
using ContractMonitor.Application.Interfaces;
using ContractMonitor.Domain.Entities;

namespace ContractMonitor.Application.Services;

public class GetContractsService
{
    private readonly IContractRepository _repository;

    public GetContractsService(IContractRepository repository)
    {
        _repository = repository;
    }

    public async Task<(IReadOnlyList<Contract> Items, int TotalCount)> ExecuteAsync(
        int page,
        int pageSize)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(
                nameof(page), "A página deve ser maior que zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "O tamanho da página deve estar entre 1 e 100.");

        return await _repository.GetPagedAsync(page, pageSize);
    }
}
