using MediatR;
using PdfProcessing.Application;
using PdfProcessing.BackgroundWorker.Messaging;
using PdfProcessing.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddWorkerInfrastructure(builder.Configuration);
builder.Services.AddHostedService<PdfProcessingConsumer>();

var host = builder.Build();
host.Run();
