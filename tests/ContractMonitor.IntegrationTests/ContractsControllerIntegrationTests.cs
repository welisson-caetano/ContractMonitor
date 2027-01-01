using System.Net;
using System.Net.Http.Json;
using ContractMonitor.Application.Contracts;
using ContractMonitor.Infrastructure.Persistence;
using ContractMonitor.IntegrationTests.Factories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ContractMonitor.Domain.Entities;
using ContractMonitor.Domain.Enums;

namespace ContractMonitor.IntegrationTests;

public class ContractsControllerIntegrationTests
{
    [Fact]
    public async Task CreateContract_WithValidData_ShouldReturn201AndPersistContract()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ContractMonitorDbContext>();

            await dbContext.Database.EnsureCreatedAsync();
        }

        var request = new CreateContractRequest(
            "Contrato de Integração",
            DateTime.UtcNow.Date,
            DateTime.UtcNow.Date.AddDays(30),
            15000m
        );

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/Contracts",
            request);

        // Assert - HTTP
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        // Assert - Database
        using var verificationScope = factory.Services.CreateScope();

        var verificationDbContext = verificationScope.ServiceProvider
            .GetRequiredService<ContractMonitorDbContext>();

        var savedContract = await verificationDbContext.Contracts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Name == request.Name);

        Assert.NotNull(savedContract);
        Assert.Equal(request.Name, savedContract.Name);
        Assert.Equal(request.Value, savedContract.Value);
        Assert.Equal(request.StartDate, savedContract.StartDate);
        Assert.Equal(request.EndDate, savedContract.EndDate);
    }

    [Fact]
    public async Task CancelContract_WithValidData_ShouldReturn204AndPersistCancellation()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ContractMonitorDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        var contract = new Contract(
            "Contrato para Cancelamento",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            15000m);

        await dbContext.Contracts.AddAsync(contract);
        await dbContext.SaveChangesAsync();

        var request = new CancelContractRequest(
            "Encerramento solicitado pelo cliente");

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/Contracts/{contract.Id}/cancel",
            request);

        // Assert - HTTP
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Assert - Database
        using var verificationScope = factory.Services.CreateScope();

        var verificationDbContext = verificationScope.ServiceProvider
            .GetRequiredService<ContractMonitorDbContext>();

        var cancelledContract = await verificationDbContext.Contracts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == contract.Id);

        Assert.NotNull(cancelledContract);
        Assert.NotNull(cancelledContract.CancellationDate);
        Assert.Equal(
            request.Reason,
            cancelledContract.CancellationReason);
        Assert.Equal(ContractStatus.Cancelled, cancelledContract.Status);
    }

    [Fact]
    public async Task CancelContract_WhenAlreadyCancelled_ShouldReturn409Conflict()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ContractMonitorDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        var contract = new Contract(
            "Contrato já cancelado",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            15000m);

        contract.Cancel("Cancelamento inicial");

        await dbContext.Contracts.AddAsync(contract);
        await dbContext.SaveChangesAsync();

        var request = new CancelContractRequest(
            "Segunda tentativa de cancelamento");

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/Contracts/{contract.Id}/cancel",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CancelContract_WhenContractDoesNotExist_ShouldReturn404NotFound()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ContractMonitorDbContext>();

            await dbContext.Database.EnsureCreatedAsync();
        }

        var contractId = Guid.NewGuid();

        var request = new CancelContractRequest(
            "Tentativa de cancelamento");

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/Contracts/{contractId}/cancel",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CancelContract_WithEmptyReason_ShouldReturn400BadRequest()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ContractMonitorDbContext>();

        await dbContext.Database.EnsureCreatedAsync();

        var contract = new Contract(
            "Contrato para teste de validação",
            DateTime.Today,
            DateTime.Today.AddDays(30),
            15000m);

        await dbContext.Contracts.AddAsync(contract);
        await dbContext.SaveChangesAsync();

        var request = new CancelContractRequest("   ");

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/Contracts/{contract.Id}/cancel",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}