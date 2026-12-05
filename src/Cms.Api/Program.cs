using Cms.Api;
using Cms.SharedKernel.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddModules(builder.Configuration, ModuleCatalog.All);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    // OpenAPI document at /openapi/v1.json. The admin app generates its typed API client from it
    // (see src/Cms.Admin/README.md).
    app.MapOpenApi();
}

app.MapModules();

await app.RunAsync();

/// <summary>Exposed so integration tests can host the API with WebApplicationFactory.</summary>
public partial class Program;
