using BankAPI.DAL;
using BankAPI.Services.Implementations;
using BankAPI.Services.Interfaces;
using BankAPI.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext with PostgreSQL
builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BankingDbConnection")));

// Register services
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Swagger
builder.Services.AddSwaggerGen(x =>
{
    x.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "My Banking API doc",
        Version = "v2",
        Description = "This is my very first Bank API",
        Contact = new OpenApiContact
        {
            Name = "Lukman Adeoye",
            Email = "adeoyelukman08@gmail.com",
            Url = new Uri("https://github.com/Lukman0165")
        }
    });
});

// Controllers
builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "My Banking API doc");
        //var prefix = string.IsNullOrEmpty(x.RoutePrefix) ? "." : "..";
        //x.SwaggerEndpoint($"{prefix}/swagger/v2/swagger.json", "My Banking API doc")
    });
}

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
