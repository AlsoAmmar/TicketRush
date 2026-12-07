using Catalog.API.Endpoints;
using Catalog.API.Grpc;
using Catalog.Application;
using Catalog.Infrastructure;
using Catalog.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddGrpc();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await app.Services.SeedDatabaseAsync();

app.UseHttpsRedirection();

app.MapEventsEndpoint();
app.MapVenuesEndpoint();
app.MapGrpcService<CatalogGrpcService>();

app.Run();