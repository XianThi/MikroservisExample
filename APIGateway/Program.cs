using APIGateway.Middlewares;
using Microsoft.AspNetCore.Hosting;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("ocelotSettings.Development.json", optional: false, reloadOnChange: true);
else
    builder.Configuration.AddJsonFile("ocelotSettings.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot();
ILoggerFactory loggerFactory = LoggerFactory.Create(loggingBuilder =>
{
    loggingBuilder
        .AddConsole()
        .SetMinimumLevel(LogLevel.Information);
});
builder.Services.AddSingleton(loggerFactory);
var app = builder.Build();
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapGet("/", async context =>
    {
        await context.Response.WriteAsync("API Gateway is running...");
    });
});
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseOcelot().Wait();

app.Run();
