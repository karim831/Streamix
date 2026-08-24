using Application;
using Infrastructure;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Presentation;
using Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPresentationServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(ops =>
    {
        ops.SwaggerEndpoint("/openapi/v1.json", "Presentation | v1");
    });

    await app.MigrateDatabaseAsync();
}

app.UseAuthentication();

app.MapEndpoints();

app.Run();