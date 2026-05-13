using MediatR;
using Microsoft.AspNetCore.Mvc;
using PdfProcessing.Application.Commands.UploadPdf;
using PdfProcessing.Application.Common;
using PdfProcessing.Application.Models;
using PdfProcessing.Application.Queries.GetPdfDocumentContent;
using PdfProcessing.Application.Queries.ListPdfDocuments;

namespace PdfProcessing.ApiGateway.Controllers;

[ApiController]
[Route("api/pdfs")]
public sealed class PdfDocumentsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Загрузка PDF-файла. Документ сохраняется на диск, в БД создаётся запись со статусом Pending и задача уходит в RabbitMQ.
    /// </summary>
    [HttpPost]
    [RequestFormLimits(MultipartBodyLengthLimit = PdfUploadConstraints.MaxFileSizeBytes)]
    [RequestSizeLimit(PdfUploadConstraints.MaxFileSizeBytes)]
    [ProducesResponseType(typeof(PdfDocumentCreatedDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<PdfDocumentCreatedDto>> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new UploadPdfCommand(file), cancellationToken);

        return outcome switch
        {
            UploadPdfSucceeded s => CreatedAtAction(nameof(GetContent), new { id = s.Dto.Id }, s.Dto),
            UploadPdfValidationFailed v => BadRequest(v.Message),
            UploadPdfQueuePublishFailed => Problem(
                detail: "Не удалось поставить документ в очередь обработки.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }

    /// <summary>
    /// Список загруженных PDF с пагинацией (page начинается с 1).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedPdfDocumentsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedPdfDocumentsDto>> List(
        [FromQuery] int page = PagingConstraints.DefaultPage,
        [FromQuery] int pageSize = PagingConstraints.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest("Параметр page должен быть не меньше 1.");
        }

        if (pageSize is < 1 or > PagingConstraints.MaxPageSize)
        {
            return BadRequest($"Параметр pageSize должен быть от 1 до {PagingConstraints.MaxPageSize}.");
        }

        var result = await mediator.Send(new ListPdfDocumentsQuery(page, pageSize), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Фрагмент текстового содержимого PDF. Полный текст читайте порциями: textSkip / textTake.
    /// </summary>
    [HttpGet("{id:guid}/content")]
    [ProducesResponseType(typeof(PdfDocumentContentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PdfDocumentContentDto>> GetContent(
        Guid id,
        [FromQuery] int textSkip = 0,
        [FromQuery] int textTake = PdfContentConstraints.DefaultTextTake,
        CancellationToken cancellationToken = default)
    {
        if (textSkip < 0)
        {
            return BadRequest("Параметр textSkip должен быть не меньше 0.");
        }

        if (textTake is < 1 or > PdfContentConstraints.MaxTextTake)
        {
            return BadRequest(
                $"Параметр textTake должен быть от 1 до {PdfContentConstraints.MaxTextTake}.");
        }

        var doc = await mediator.Send(new GetPdfDocumentContentQuery(id, textSkip, textTake), cancellationToken);
        if (doc is null)
        {
            return NotFound();
        }

        return Ok(doc);
    }
}
