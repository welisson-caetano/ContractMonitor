using ContractMonitor.Application.Interfaces;
using ContractMonitor.Domain.Entities;
using ContractMonitor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContractMonitor.Infrastructure.Repositories;

public class ContractRepository : IContractRepository 
{
        private readonly ContractMonitorDbContext _context;

    public ContractRepository(ContractMonitorDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Contract contract)
    {
        await _context.Contracts.AddAsync(contract);
        await _context.SaveChangesAsync();
    }

    public async Task<Contract?> GetByIdAsync(Guid id)
    {
        return await _context.Contracts
            .FirstOrDefaultAsync(c => c.Id == id);
    } 

    public async Task<(IReadOnlyList<Contract> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize)
    {
        var query = _context.Contracts
            .AsNoTracking()
            .OrderBy(c => c.Name);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
    public async Task UpdateAsync(Contract contract)
    {
        _context.Contracts.Update(contract);
        await _context.SaveChangesAsync();
    }
}