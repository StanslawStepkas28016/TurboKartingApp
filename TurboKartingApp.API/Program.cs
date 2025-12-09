using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TurboKartingApp.Application;
using TurboKartingApp.Domain;
using TurboKartingApp.Extensions;
using TurboKartingApp.Hubs;
using TurboKartingApp.Infrastructure;
using TurboKartingApp.Infrastructure.Persistence.Contexts;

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

    TurboKartingAppDbContext dbContext =
        scope.ServiceProvider.GetRequiredService<TurboKartingAppDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Map controllers.
app.MapControllers();

// Map the gokarts-hub.
app.MapHub<TurboKartingAppHub>("turbo-karting-app-hub");

app.Run();