using MediatR;
using Microsoft.Extensions.Options;
using PdfProcessing.Application.Commands.ProcessPdfDocument;
using PdfProcessing.Contracts;
using PdfProcessing.Infrastructure.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace PdfProcessing.BackgroundWorker.Messaging;

public sealed class PdfProcessingConsumer : BackgroundService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<PdfProcessingConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public PdfProcessingConsumer(
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<PdfProcessingConsumer> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            UserName = _options.UserName,
            Password = _options.Password,
            VirtualHost = _options.VirtualHost,
            DispatchConsumersAsync = true
        };

        if (_options.Port is { } port)
        {
            factory.Port = port;
        }

        _connection = factory.CreateConnection("pdf-background-worker");
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(PdfMessaging.ExchangeName, ExchangeType.Direct, durable: true);
        _channel.QueueDeclare(PdfMessaging.QueueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(PdfMessaging.QueueName, PdfMessaging.ExchangeName, PdfMessaging.RoutingKey);
        _channel.BasicQos(0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += (_, ea) => HandleMessageAsync(ea, stoppingToken);

        _channel.BasicConsume(PdfMessaging.QueueName, autoAck: false, consumer);

        _logger.LogInformation("Ожидание сообщений из очереди {Queue}", PdfMessaging.QueueName);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // остановка хоста
        }
    }

    private async Task HandleMessageAsync(BasicDeliverEventArgs ea, CancellationToken cancellationToken)
    {
        if (_channel is null)
        {
            return;
        }

        try
        {
            var message = JsonSerializer.Deserialize<ProcessPdfDocumentMessage>(ea.Body.Span, SerializerOptions);
            if (message is null || message.DocumentId == Guid.Empty)
            {
                _logger.LogWarning("Получено некорректное сообщение, подтверждаем удаление из очереди.");
                _channel.BasicAck(ea.DeliveryTag, multiple: false);
                return;
            }

            await using var scope = _scopeFactory.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new ProcessPdfDocumentCommand(message.DocumentId), cancellationToken);
            _channel.BasicAck(ea.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке сообщения из RabbitMQ");
            _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
        }
    }

    public override void Dispose()
    {
        try
        {
            _channel?.Close();
            _connection?.Close();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ошибка при закрытии соединения RabbitMQ.");
        }

        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
