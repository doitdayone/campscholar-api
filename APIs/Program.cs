using APIs.Extensions;
using CleanBase.Core.Api.Authorization;
using CleanBase.Core.Api.Extensions;
using CleanBase.Core.Api.Middlewares;
using CleanBase.Core.Data.Policies.Base;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Filter;
using CleanBase.Core.Filter;
using CleanBase.Core.Infrastructure.Policies;
using CleanBase.Core.Services.Core;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.Services.Storage;
using Core.ViewModels.Profiles;
using Domain;
using Domain.Hubs;
using Domain.Validators;
using Hangfire;
using Hangfire.PostgreSql;
using Infrastructure;
using Infrastructure.Caching.Redis;
using Infrastructure.Jobs;
using Infrastructure.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.Json.Serialization;

// Create builder
var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://dev.campscholar.org")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddSignalR();

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Configure logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

// Add Serilog as a singleton logger
builder.Services.AddSingleton(Log.Logger);


// Configure configuration sources
//var vaultName = config["KeyVault:VaultName"];
//var clientId = config["AzureAD:ClientId"];
//var clientSecret = config["AzureAD:ClientSecret"];
//var tenantId = config["AzureAD:TenantId"];

//var credential = new ClientSecretCredential(tenantId,clientId, clientSecret);

//builder.Configuration.AddAzureKeyVault(
//    new Uri($"https://styleup-dev-key.vault.azure.net/"),
//    credential
//);


// Add services to the container
builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                });
builder.Services.AddEndpointsApiExplorer();

// Configure authentication and authorization
builder.Services.AddSingleton<IAuthorizationHandler, RolePermissionHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, AuthorizationPolicyProvider>();

// Add Hangfire
var hangfireOptions = new PostgreSqlStorageOptions
{
    QueuePollInterval = TimeSpan.FromSeconds(5),
    PrepareSchemaIfNecessary = true,
    SchemaName = "public"
};
var storage = new PostgreSqlStorage(builder.Configuration.GetConnectionString("DefaultConnection"), hangfireOptions);
builder.Services.AddHangfire(config => config.UseStorage(storage));
builder.Services.AddHangfireServer(options => options.WorkerCount = 5 * Environment.ProcessorCount);



// Register additional services
builder.Services.AddScoped<ISmartLogger, SmartLogger>();
builder.Services.AddScoped<IFilterFactory, FilterFactory>();
builder.Services.AddScoped<IIdentityProvider, IdentityProvider>();
builder.Services.AddScoped<IPolicyFactory, PolicyFactory>();
builder.Services.AddScoped<ICoreProvider, CoreProvider>();
builder.Services.AddScoped(typeof(IStorageService<>), typeof(StorageService<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWorkGeneral>();
builder.Services.AddAutoMapperProfiles();
builder.Services.RegisterValidators();
builder.Services.AddApi().RegisterInfrastructureService(builder.Configuration).RegisterDomainService(builder.Configuration);

// Build the app
var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{

}
app.UseSwaggerExtension();
// Init middleware
app.UseMiddleware<HttpInjectMiddleware>(Array.Empty<object>());
app.UseMiddleware<RequestLoggingMiddleware>(Array.Empty<object>());

app.UseExceptionConfiguration();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ActivityMiddleware>();

app.UseCors("AllowSpecificOrigin"); ;

app.MapHub<TeamHub>("/teamHub")
   .RequireCors("AllowSpecificOrigin");

app.MapHub<NotificationHub>("/notificationHub")
   .RequireCors("AllowSpecificOrigin");

app.MapHub<ContestHub>("/contestHub")
   .RequireCors("AllowSpecificOrigin");

app.UseStaticFiles();
app.MapControllers();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new DashboardAuthorizationFilter() }
});

app.Run();
