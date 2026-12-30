namespace ContractMonitor.Application.Contracts;

public record CreateContractRequest(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    decimal Value
);