namespace PdfProcessing.Contracts;

/// <summary>
/// Топология RabbitMQ, общая для API Gateway и Background Worker.
/// </summary>
public static class PdfMessaging
{
    public const string ExchangeName = "pdf.documents";
    public const string QueueName = "pdf.documents.process";
    public const string RoutingKey = "process";
}
