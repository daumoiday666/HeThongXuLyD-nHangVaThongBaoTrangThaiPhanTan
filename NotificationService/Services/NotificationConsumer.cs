using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NotificationService.Hubs;
using NotificationService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationService.Services;

public class NotificationConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationConsumer> _logger;
    private readonly IConfiguration _configuration;
    private const string QueueName = "notification_queue";

    public NotificationConsumer(IServiceScopeFactory scopeFactory, ILogger<NotificationConsumer> logger, IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var section = _configuration.GetSection("RabbitMQ");
        var host = section["Host"] ?? "rabbitmq";
        var port = int.TryParse(section["Port"], out var parsedPort) ? parsedPort : 5672;
        var user = section["User"] ?? "guest";
        var password = section["Pass"] ?? "guest";

        var factory = new ConnectionFactory
        {
            HostName = host,
            Port = port,
            UserName = user,
            Password = password
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(queue: QueueName,
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);

            try
            {
                var message = JsonSerializer.Deserialize<NotificationMessage>(json);
                if (message is null)
                {
                    _logger.LogWarning("Received empty notification message.");
                    return;
                }

                using var scope = _scopeFactory.CreateScope();
                var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<OrderHub>>();

                await hubContext.Clients.All.SendAsync("ReceiveOrderStatus", message.OrderId, message.Status);

                _logger.LogInformation("Sent notification for Order {OrderId} status {Status} to all clients.",
                    message.OrderId, message.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process notification message: {Message}", json);
            }
        };

        channel.BasicConsume(queue: QueueName, autoAck: false, consumer: consumer);

        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }
}