using ContractMonitor.Domain.Enums;

namespace ContractMonitor.Domain.Entities;

public class Contract
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal Value { get; private set; }
    public ContractStatus Status =>
    CancellationDate.HasValue
        ? ContractStatus.Cancelled
        : DateTime.UtcNow.Date > EndDate.Date
            ? ContractStatus.Expired
            : ContractStatus.Active;

public bool IsActive => Status == ContractStatus.Active;

    public DateTime? CancellationDate { get; private set; }
    public string? CancellationReason { get; private set; }

    private Contract()
    {
        Name = string.Empty;
    }

    public Contract(
        string name,
        DateTime startDate,
        DateTime endDate,
        decimal value)
    {
        Validate(name, startDate, endDate, value);

        Id = Guid.NewGuid();
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
        Value = value;
    }

    private static void Validate(
        string name,
        DateTime startDate,
        DateTime endDate,
        decimal value)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Contract name is required.");

        if (endDate <= startDate)
            throw new ArgumentException(
                "Contract end date must be after start date.");

        if (value <= 0)
            throw new ArgumentException(
                "Contract value must be greater than zero.");
    }

    public void Cancel(string reason)
    {
        if (Status != ContractStatus.Active)
            throw new InvalidOperationException(
                "Only active contracts can be cancelled.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException(
                "Cancellation reason is required.",
                nameof(reason));

        CancellationDate = DateTime.UtcNow;
        CancellationReason = reason.Trim();
    }
    public void Update(
    string name,
    DateTime startDate,
    DateTime endDate,
    decimal value)
    {
        if (Status == ContractStatus.Cancelled)
            throw new InvalidOperationException(
                "Cancelled contracts cannot be updated.");

        Validate(name, startDate, endDate, value);

        Name = name;
        StartDate = startDate;
        EndDate = endDate;
        Value = value;
    }
}