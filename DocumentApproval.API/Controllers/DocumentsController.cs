using DocumentApproval.API.Extensions;
using DocumentApproval.API.Models;
using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentApproval.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = AppRoles.Engineer + "," + AppRoles.Manager)]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        private string UserId 
            => User.FindFirst("sub")?.Value ?? string.Empty;

        private string UserRole 
            => User.FindFirst("role")?.Value ?? string.Empty;

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<DocumentDto>),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] DocumentFilterRequest filter,CancellationToken cancellationToken)
        {
            var result = await _documentService.GetAllAsync(
                UserId,
                UserRole,
                filter,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(DocumentDto),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById(Guid id,CancellationToken cancellationToken)
        {
            var result = await _documentService.GetByIdAsync(
                id,
                UserId,
                UserRole,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.Engineer)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(55 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 55 * 1024 * 1024)]
        [ProducesResponseType(typeof(DocumentDto),StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Submit([FromForm] SubmitDocumentForm request,CancellationToken cancellationToken)
        {
            await using var stream = request.File.OpenReadStream();

            var upload = new DocumentUpload
            {
                Content = stream,
                FileName = request.File.FileName,
                Length = request.File.Length
            };

            var result = await _documentService.SubmitAsync(
                request,
                upload,
                UserId,
                UserRole,
                cancellationToken);

            if (result.IsFailure)
            {
                return result.ToActionResult();
            }

            return CreatedAtAction(nameof(GetById),new { id = result.Value.Id },result.Value);
        }

        [HttpPatch("{id:guid}/review")]
        [Authorize(Roles = AppRoles.Manager)]
        [ProducesResponseType(typeof(DocumentDto),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Review(Guid id,[FromBody] ReviewDocumentRequest request,CancellationToken cancellationToken)
        {
            var result = await _documentService.ReviewAsync(
                id,
                request,
                UserId,
                UserRole,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("{id:guid}/resubmit")]
        [Authorize(Roles = AppRoles.Engineer)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(55 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 55 * 1024 * 1024)]
        [ProducesResponseType(typeof(DocumentDto),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Resubmit(Guid id,[FromForm] ResubmitDocumentForm request,CancellationToken cancellationToken)
        {
            await using var stream =request.File.OpenReadStream();

            var upload = new DocumentUpload
            {
                Content = stream,
                FileName = request.File.FileName,
                Length = request.File.Length
            };

            var result = await _documentService.ResubmitAsync(
                id,
                request,
                upload,
                UserId,
                UserRole,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{id:guid}/file")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFile(Guid id,[FromQuery] int? version,[FromQuery] bool download,CancellationToken cancellationToken)
        {
            var result = await _documentService.GetFileAsync(id,version,UserId,UserRole,cancellationToken);

            if (result.IsFailure)
                return result.ToActionResult();

            var file = result.Value;

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "private, no-store";

            if (download)
                return File(file.Content, file.ContentType, file.FileName, enableRangeProcessing: true);

            return File(file.Content,file.ContentType,enableRangeProcessing: true);
        }
        [HttpGet("{id:guid}/history")]
        [ProducesResponseType(typeof(IReadOnlyList<DocumentHistoryDto>),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHistory(Guid id,CancellationToken cancellationToken)
        {
            var result = await _documentService.GetHistoryAsync(id,UserId,UserRole,cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("statistics")]
        [ProducesResponseType(typeof(DocumentStatisticsDto),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
        {
            var result = await _documentService.GetStatisticsAsync(UserId,UserRole,cancellationToken);

            return result.ToActionResult();
        }
    }
}
