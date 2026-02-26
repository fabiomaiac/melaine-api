using Microsoft.EntityFrameworkCore;
using Melaine.Api.Middlewares;
using Melaine.Domain.Interfaces.Repositories;
using Melaine.Domain.Interfaces.Services;
using Melaine.Infra.Data;
using Melaine.Infra.ExternalServices;
using Melaine.Infra.Repositories;
using Melaine.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=melaine.db"));

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<IZipCodeService, ViaCepService>(client =>
{
    client.BaseAddress = new Uri("https://viacep.com.br");
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();