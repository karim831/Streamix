using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Presentation;
using Presentation.Shared.Database;
using Presentation.Shared.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
    app.UseSwaggerUI(ops =>
    {
        ops.SwaggerEndpoint("/openapi/v1.json", "Streamix | v1");
    });

    await app.MigrateDatabaseAsync();
}

app.UseExceptionHandler();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();


app.MapEndpoints();
app.MapHealthChecks("/health", new HealthCheckOptions()
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.ToDictionary(
                x => x.Key,
                x => new
                {
                    status = x.Value.Status.ToString(),
                    exception = x.Value.Exception?.Message
                })
        });
    }
});

app.Run();
