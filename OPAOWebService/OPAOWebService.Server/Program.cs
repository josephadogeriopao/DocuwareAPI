using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using OPAOWebService.Server.Infrastructure.Extensions;
using OPAOWebService.Server.Services;
using OPAOWebService.Server.Services.Interfaces;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. REST API for React Frontend
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 2. Shared Business Services & CoreWCF SOAP Server
builder.Services.AddProjectServices();
builder.Services.AddScoped<OPAOService>(); // Required if OPAOService has constructor parameters
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// 3. OpenAPI + Interactive UI for React Frontend REST Endpoints
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();            // JSON spec: /openapi/v1.json
    app.MapScalarApiReference(); // Visual UI: /scalar/v1
}

// 4. CoreWCF SOAP Endpoint & WSDL (Must run BEFORE MapStaticAssets / MapFallbackToFile)
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<OPAOService>(serviceOptions =>
    {
        serviceOptions.DebugBehavior.IncludeExceptionDetailInFaults = app.Environment.IsDevelopment();
    });

    // FIX: Use BasicHttpSecurityMode.Transport for https://localhost:7169
    var httpsBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
    serviceBuilder.AddServiceEndpoint<OPAOService, ICamaResSoapService>(
        httpsBinding, "/OPAOService.svc");

    // Optional: Also allow plain HTTP on port 5159 if needed
    serviceBuilder.AddServiceEndpoint<OPAOService, ICamaResSoapService>(
        new BasicHttpBinding(), "/OPAOService.svc");

    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
    serviceMetadataBehavior.HttpsGetEnabled = true;
});

app.MapControllers();

// 5. Static Files & React SPA Fallback (Keep AFTER UseServiceModel)
app.UseDefaultFiles();
app.MapStaticAssets();
app.MapFallbackToFile("/index.html");

app.Run();
