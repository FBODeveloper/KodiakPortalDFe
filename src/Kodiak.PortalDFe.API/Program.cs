using Kodiak.PortalDFe.API.Middleware;
using Kodiak.PortalDFe.Core.Interfaces;
using Kodiak.PortalDFe.Infra.Data;
using Kodiak.PortalDFe.Infra.Data.Repositories;
using Kodiak.PortalDFe.Infra.Services;
using Kodiak.PortalDFe.Infra.Storage;
using Kodiak.PortalDFe.UseCases.DfeParceiro;
using Kodiak.PortalDFe.UseCases.EmpresaKodiak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Kodiak Portal DFe API",
        Version = "v1",
        Description = "API para armazenamento e distribuição de DFe's"
    });

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key via header X-Api-Key",
        Name = "X-Api-Key",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(ApiKeyAuthenticationOptions.DefaultScheme)
    .AddApiKey();

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder(ApiKeyAuthenticationOptions.DefaultScheme)
        .RequireAuthenticatedUser()
        .Build();
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
var storagePath = builder.Configuration["Storage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "storage");

builder.Services.AddSingleton<IEmpresaKodiakRepository>(new EmpresaKodiakRepository(connectionString));
builder.Services.AddSingleton<IDfeParceiroRepository>(new DfeParceiroRepository(connectionString));
builder.Services.AddSingleton<IFileStorageService>(new LocalFileStorageService(storagePath));
builder.Services.AddSingleton<IHashService, HashService>();
builder.Services.AddSingleton<IApiKeyValidator>(new ApiKeyValidator(connectionString));

builder.Services.AddScoped<CreateEmpresaKodiakUseCase>();
builder.Services.AddScoped<UpdateEmpresaKodiakUseCase>();
builder.Services.AddScoped<ToggleEmpresaKodiakUseCase>();
builder.Services.AddScoped<GetAllEmpresaKodiakUseCase>();
builder.Services.AddScoped<GetByIdEmpresaKodiakUseCase>();
builder.Services.AddScoped<SendDfeXmlUseCase>();
builder.Services.AddScoped<GetDfeXmlUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await DatabaseInitializer.InitializeAsync(connectionString);

app.Run();
