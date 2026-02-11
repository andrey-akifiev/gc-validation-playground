using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GcValidationPlayground.Api.Data;
using GcValidationPlayground.Api.Services;
using GcValidationPlayground.Api.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "GC Validation Playground API",
        Version = "v1",
        Description = "Validate and import accounts and locations CSV files."
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost,1433;Database=GcValidation;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddSingleton<AccountRowValidator>();
builder.Services.AddSingleton<LocationRowValidator>();
builder.Services.AddScoped<ImportService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "GC Validation Playground API v1");
});
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
