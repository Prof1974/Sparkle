using Microsoft.AspNetCore.Mvc.Authorization;
using Sparkle.API.Jobs;
using Sparkle.API.Middleware;
using Sparkle.Application;
using Sparkle.Persistence;
using Sparkle.Infrastructure;
using Sparkle.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AuthorizeFilter("isadmin"));
}); 
builder.Services.AddPersistenceServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();
builder.Services.AddSecurityServices();

builder.Services.AddHostedService<AppointmentsReminderJob>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCustomExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
