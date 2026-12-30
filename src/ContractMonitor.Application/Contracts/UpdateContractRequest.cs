
namespace ContractMonitor.Application.Contracts;

public record UpdateContractRequest(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    decimal Value
);
