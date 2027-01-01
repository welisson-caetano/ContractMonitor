using ContractMonitor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ContractMonitor.Application.Services;
using ContractMonitor.Application.Interfaces;
using ContractMonitor.Application.Contracts;
using ContractMonitor.Infrastructure.Repositories;
using ContractMonitor.Domain.Entities;
using ContractMonitor.API.Exceptions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ContractMonitorDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<CreateContractService>();
builder.Services.AddScoped<GetContractByIdService>();
builder.Services.AddScoped<GetContractsService>();
builder.Services.AddScoped<UpdateContractService>();
builder.Services.AddScoped<CancelContractService>();
builder.Services.AddControllers();


var app = builder.Build();
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program { }

