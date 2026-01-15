using Fiscal.Cte.Application.Interfaces;
using Fiscal.Cte.Application.Services;
using Fiscal.Cte.Infrastructure;
using Fiscal.Cte.Infrastructure.Certificates;
using Fiscal.Cte.Infrastructure.SoapClients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Fiscal CT-e API", Version = "v1", Description = "API para consulta de CT-e via SOAP/SEFAZ" });
});

// Configure CT-e options
builder.Services.Configure<CTeWebServiceOptions>(
    builder.Configuration.GetSection(CTeWebServiceOptions.SectionName));

// Register services
builder.Services.AddSingleton<CertificateService>();
builder.Services.AddScoped<ICTeStatusServicoClient, CTeStatusServicoClient>();
builder.Services.AddScoped<ICTeConsultaClient, CTeConsultaClient>();
builder.Services.AddScoped<CTeService>();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Initialize certificate on startup
var certificateService = app.Services.GetRequiredService<CertificateService>();
var config = builder.Configuration.GetSection(CTeWebServiceOptions.SectionName).Get<CTeWebServiceOptions>();

if (config?.Certificate != null && !string.IsNullOrEmpty(config.Certificate.PfxPath))
{
    try
    {
        certificateService.LoadCertificate(config.Certificate.PfxPath, config.Certificate.Password);
        app.Logger.LogInformation("✓ Certificado carregado com sucesso");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "⚠ Não foi possível carregar o certificado. Configure em appsettings.json");
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fiscal CT-e API v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Logger.LogInformation("🚀 Fiscal CT-e API iniciada");

app.Run();
