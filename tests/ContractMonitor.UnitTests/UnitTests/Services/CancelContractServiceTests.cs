
using ContractMonitor.Application.Interfaces;
using ContractMonitor.Application.Services;
using ContractMonitor.Domain.Entities;
using Moq;

namespace ContractMonitor.UnitTests.Services;

public class CancelContractServiceTests
{
    private readonly Mock<IContractRepository> _repository;
    private readonly CancelContractService _service;

    public CancelContractServiceTests()
    {
        _repository = new Mock<IContractRepository>();
        _service = new CancelContractService(_repository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidContract_ShouldCancelContract()
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        _repository
            .Setup(r => r.GetByIdAsync(contract.Id))
            .ReturnsAsync(contract);

        // Act
        await _service.ExecuteAsync(
            contract.Id,
            "Encerramento solicitado pelo cliente");

        // Assert
        Assert.False(contract.IsActive);
        Assert.NotNull(contract.CancellationDate);

        _repository.Verify(
            r => r.UpdateAsync(contract),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistingContract_ShouldThrowException()
    {
        // Arrange
        var contractId = Guid.NewGuid();

        _repository
            .Setup(r => r.GetByIdAsync(contractId))
            .ReturnsAsync((Contract?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.ExecuteAsync(
                contractId,
                "Solicitação do cliente"));

        _repository.Verify(
            r => r.UpdateAsync(It.IsAny<Contract>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithAlreadyCancelledContract_ShouldThrowException()
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        contract.Cancel("Primeiro cancelamento");

        _repository
            .Setup(r => r.GetByIdAsync(contract.Id))
            .ReturnsAsync(contract);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ExecuteAsync(
                contract.Id,
                "Segundo cancelamento"));

        _repository.Verify(
            r => r.UpdateAsync(It.IsAny<Contract>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ExecuteAsync_WithEmptyReason_ShouldThrowException(
        string reason)
    {
        // Arrange
        var contract = new Contract(
            "Contrato A",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            1000m);

        _repository
            .Setup(r => r.GetByIdAsync(contract.Id))
            .ReturnsAsync(contract);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ExecuteAsync(contract.Id, reason));

        _repository.Verify(
            r => r.UpdateAsync(It.IsAny<Contract>()),
            Times.Never);
    }
}
