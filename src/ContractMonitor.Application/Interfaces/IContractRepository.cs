using ContractMonitor.Domain.Entities;

namespace ContractMonitor.Application.Interfaces;

public interface IContractRepository
{
    Task AddAsync(ContractMonitor.Domain.Entities.Contract contract);

    Task<ContractMonitor.Domain.Entities.Contract?> GetByIdAsync(Guid id);

    Task<(IReadOnlyList<Contract> Items, int TotalCount)> GetPagedAsync(
    int page,
    int pageSize);

    Task UpdateAsync(Contract contract);
}