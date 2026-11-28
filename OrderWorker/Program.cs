using Microsoft.EntityFrameworkCore;
using OrderWorker;
using OrderWorker.Data;
using OrderWorker.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHostedService<OrderConsumer>();
builder.Services.AddSingleton<RabbitMqProducer>();

var host = builder.Build();
host.Run();
