using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.Repositories;
using SegurosApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<CoberturaRepository>();
builder.Services.AddScoped<PolizaRepository>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<CoberturaService>();
builder.Services.AddScoped<PolizaService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();


app.UseSwagger();
app.UseSwaggerUI();


app.UseAuthorization();

app.MapControllers();

app.Run();
