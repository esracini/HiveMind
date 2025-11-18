using HiveMindAPI.Application.Repositories;
using HiveMindAPI.Domain.Entities;
using HiveMindAPI.Persistence;
using HiveMindAPI.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddPersistenceServices(builder.Configuration);

// REPOSITORY DI REGISTRATION
builder.Services.AddScoped<IReadRepository<Country>, CountryReadRepository>();
builder.Services.AddScoped<IWriteRepository<Country>, CountryWriteRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
