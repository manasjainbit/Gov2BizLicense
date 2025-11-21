using DocumentService.API.Services;
using EventBus;
using EventBus.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IStorageService _storageService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        IStorageService storageService,
        IEventBus eventBus,
        ILogger<DocumentsController> logger)
    {
        _storageService = storageService;
        _eventBus = eventBus;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentDto dto)
    {
        try
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("No file uploaded");

            // Validate file size (max 10MB)
            if (dto.File.Length > 10 * 1024 * 1024)
                return BadRequest("File size exceeds 10MB limit");

            // Validate file type
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
            var extension = Path.GetExtension(dto.File.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return BadRequest("Invalid file type");

            using var stream = dto.File.OpenReadStream();
            var storagePath = await _storageService.UploadFileAsync(
                stream,
                dto.File.FileName,
                dto.File.ContentType);

            var documentId = Guid.NewGuid();

            _eventBus.Publish(new DocumentUploadedEvent
            {
                TenantId = GetTenantIdFromToken(),
                DocumentId = documentId,
                LicenseId = dto.LicenseId,
                FileName = dto.File.FileName,
                FileType = extension,
                FileSize = dto.File.Length
            });

            return Ok(new
            {
                documentId,
                fileName = dto.File.FileName,
                storagePath,
                fileSize = dto.File.Length,
                uploadDate = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading document");
            return StatusCode(500, "An error occurred while uploading the document");
        }
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadDocument(string id)
    {
        try
        {
            var stream = await _storageService.DownloadFileAsync(id);
            return File(stream, "application/octet-stream");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading document {DocumentId}", id);
            return NotFound("Document not found");
        }
    }

    [HttpGet("{id}/url")]
    public async Task<IActionResult> GetDocumentUrl(string id)
    {
        try
        {
            var url = await _storageService.GetPresignedUrlAsync(id);
            return Ok(new { url });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating URL for document {DocumentId}", id);
            return StatusCode(500, "An error occurred while generating document URL");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> DeleteDocument(string id)
    {
        try
        {
            await _storageService.DeleteFileAsync(id);
            return Ok(new { message = "Document deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document {DocumentId}", id);
            return StatusCode(500, "An error occurred while deleting the document");
        }
    }

    private Guid GetTenantIdFromToken()
    {
        var tenantIdClaim = User.Claims.FirstOrDefault(c => c.Type == "tenantId");
        return tenantIdClaim != null ? Guid.Parse(tenantIdClaim.Value) : Guid.Empty;
    }
}

public class UploadDocumentDto
{
    public Guid LicenseId { get; set; }
    public IFormFile? File { get; set; }
    public string? DocumentType { get; set; }
}
