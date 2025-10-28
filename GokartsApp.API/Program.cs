using AutoMapper;
using GokartsApp.Application;
using GokartsApp.Domain;
using GokartsApp.Extensions;
using GokartsApp.Hubs;
using GokartsApp.Infrastructure;
using GokartsApp.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add logging via Serilog.
builder.Host.AddSerilogLogging();

// Add Clean Architecture layers.
builder.Services.AddApplicationLayer(builder.Configuration);
builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddDomainLayer(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SignalR.
builder.Services.AddSignalR();

// Add symmetric auth and swagger auth extension.
builder.Services.AddSymmetricAuth(builder.Configuration);
builder.Services.AddSwaggerAuth();

// Add CORS.
builder.Services.AddCorsPolicy(builder.Configuration);

var app = builder.Build();

// Configure request pipeline.
app.ConfigurePipeline(app.Environment);

// Ensure valid configurations for AutoMapper.
IMapper mapper = app.Services.GetRequiredService<IMapper>();
mapper.ConfigurationProvider.AssertConfigurationIsValid();

// Ensure running migrations.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    using IServiceScope scope = app.Services.CreateScope();

    GokartsDbContext dbContext =
        scope.ServiceProvider.GetRequiredService<GokartsDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Map controllers.
app.MapControllers();

// Map the gokarts-hub.
app.MapHub<GokartsHub>("gokarts-hub");

app.Run();