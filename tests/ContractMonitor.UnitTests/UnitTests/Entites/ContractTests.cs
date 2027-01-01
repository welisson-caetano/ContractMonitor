using ContractMonitor.Domain.Entities;
using ContractMonitor.Domain.Enums;

namespace ContractMonitor.UnitTests.Entities;
public class ContractTests
{
    [Fact]
    public void CreatContract_WithValidDate_ShouldCreateActiveContract()
    {
        //Arrange
        var name = "Contract de Software";
        var startDate = new DateTime(2026, 1, 1);
        var endDate = new DateTime(2027, 1, 1);
        var value = 15000m;

         // Act
        var contract = new Contract(name, startDate, endDate, value);

         // Assert
        Assert.NotEqual(Guid.Empty, contract.Id);
        Assert.Equal(name, contract.Name);
        Assert.Equal(startDate, contract.StartDate);
        Assert.Equal(endDate, contract.EndDate);
        Assert.Equal(value, contract.Value);
        Assert.True(contract.IsActive);
    }
     [Fact]
    public void CreateContract_WithEmptyName_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Contract(
                "",
                DateTime.Today,
                DateTime.Today.AddDays(30),
                1000m));
    }

    [Fact]
    public void CreateContract_WithInvalidDates_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Contract(
                "Contrato A",
                DateTime.Today,
                DateTime.Today.AddDays(-1),
                1000m));
    }

    [Fact]
    public void CreateContract_WithInvalidValue_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Contract(
                "Contrato A",
                DateTime.Today,
                DateTime.Today.AddDays(30),
                0m));
    }

    [Fact]
    public void CancelContract_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        // Act
        contract.Cancel("Encerramento solicitado pelo cliente");

        // Assert
        Assert.False(contract.IsActive);
    }

    [Fact]
    public void CancelContract_WhenAlreadyInactive_ShouldThrowException()
    {
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        contract.Cancel("Encerramento solicitado pelo cliente");

        Assert.Throws<InvalidOperationException>(() =>
            contract.Cancel("Tentativa de novo cancelamento"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CancelContract_WithEmptyReason_ShouldThrowException(string reason)
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            contract.Cancel(reason));
    }

    [Fact]
    public void CancelContract_ShouldStoreCancellationDetails()
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        var reason = "Encerramento solicitado pelo cliente";

        // Act
        contract.Cancel(reason);

        // Assert
        Assert.False(contract.IsActive);
        Assert.NotNull(contract.CancellationDate);
        Assert.Equal(reason, contract.CancellationReason);
        Assert.Equal(DateTimeKind.Utc, contract.CancellationDate!.Value.Kind);
    }

    [Fact]
    public void Contract_WithValidDates_ShouldHaveActiveStatus()
    {
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        Assert.Equal(ContractStatus.Active, contract.Status);
    }
    [Fact]
    public void CancelContract_ShouldHaveCancelledStatus()
    {
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        contract.Cancel("Encerramento solicitado");

       Assert.Equal(ContractStatus.Cancelled, contract.Status);
    }

    [Fact]
    public void Contract_WhenEndDateIsInThePast_ShouldHaveExpiredStatus()
    {
        // Arrange
        var startDate = DateTime.Today.AddDays(-60);
        var endDate = DateTime.Today.AddDays(-30);

        var contract = new Contract(
            "Contrato Expirado",
            startDate,
            endDate,
            1000m);

        // Act
        var status = contract.Status;

        // Assert
        Assert.Equal(ContractStatus.Expired, status);
    }

    [Fact]
    public void CancelContract_WhenContractIsExpired_ShouldThrowException()
    {
        // Arrange
        var contract = new Contract(
            "Contrato Expirado",
            DateTime.Today.AddDays(-60),
            DateTime.Today.AddDays(-30),
            1000m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            contract.Cancel("Tentativa de cancelamento"));
    }
}