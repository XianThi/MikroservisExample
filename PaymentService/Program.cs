using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.EventHandlers;
using PaymentService.Infrastructure;
using PaymentService.Interfaces;
using RabbitMQ.Common;
using RabbitMQ.Common.Consumers.ConcreteConsumers;
using RabbitMQ.Common.Events;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), npgsqlOptions =>
    {


    }).UseSnakeCaseNamingConvention());

builder.Services.AddRabbitMQCommon(builder.Configuration);
builder.Services.AddScoped<IPaymentService, Service>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

//RABBITMQ EVENT HANDLERS
builder.Services.AddScoped<IEventHandler<OrderCreatedEvent>, OrderCreatedEventHandler>();
builder.Services.AddScoped<IEventHandler<RefundRequestEvent>, RefundRequestEventHandler>();
//RABBITMQ CONSUMERS
builder.Services.AddHostedService<OrderCreatedConsumer>();
builder.Services.AddHostedService<RefundRequestConsumer>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
