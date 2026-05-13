using System.Text.Json;
using Microsoft.Extensions.Options;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Contracts;
using PdfProcessing.Infrastructure.Configuration;
using RabbitMQ.Client;

namespace PdfProcessing.Infrastructure.Messaging;

public sealed class RabbitMqPdfJobPublisher : IPdfJobPublisher, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly IConnection _connection;
    private readonly ILogger<RabbitMqPdfJobPublisher> _logger;

    public RabbitMqPdfJobPublisher(IOptions<RabbitMqOptions> options, ILogger<RabbitMqPdfJobPublisher> logger)
    {
        var o = options.Value;
        var factory = new ConnectionFactory
        {
            HostName = o.HostName,
            UserName = o.UserName,
            Password = o.Password,
            VirtualHost = o.VirtualHost,
            DispatchConsumersAsync = true
        };

        if (o.Port is { } port)
        {
            factory.Port = port;
        }

        _connection = factory.CreateConnection("pdf-api-gateway");
        _logger = logger;
    }

    public Task PublishProcessJobAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var channel = _connection.CreateModel();
        channel.ExchangeDeclare(PdfMessaging.ExchangeName, ExchangeType.Direct, durable: true);

        var message = new ProcessPdfDocumentMessage(documentId);
        var body = JsonSerializer.SerializeToUtf8Bytes(message, SerializerOptions);
        var props = channel.CreateBasicProperties();
        props.Persistent = true;
        props.ContentType = "application/json";
        props.MessageId = documentId.ToString("N");

        channel.BasicPublish(
            exchange: PdfMessaging.ExchangeName,
            routingKey: PdfMessaging.RoutingKey,
            mandatory: false,
            basicProperties: props,
            body: body);

        _logger.LogInformation("Сообщение обработки PDF {DocumentId} отправлено в RabbitMQ", documentId);
        return Task.CompletedTask;
    }

    public void Dispose() => _connection.Dispose();
}
