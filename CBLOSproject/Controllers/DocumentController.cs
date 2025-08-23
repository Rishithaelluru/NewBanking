using CBLOSproject.Services;
using CBLOSproject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }


        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocument(IFormFile file, int applicationId, string documentType)
        {
            var (success, message) = await _documentService.UploadDocumentAsync(file, applicationId, documentType);
            if (success)
                return Ok(message);
            return BadRequest(message);
        }

        [HttpPost("validate/{documentId}")]
        public async Task<IActionResult> ValidateDocument(int documentId)
        {
            var result = await _documentService.ValidateDocumentAsync(documentId);
            if (result)
                return Ok("Document validated.");
            return BadRequest("Validation failed.");
        }

        [HttpGet("view/{applicationId}")]
        public async Task<IActionResult> ViewUploadedDocuments(int applicationId)
        {
            var documents = await _documentService.ViewUploadedDocumentsAsync(applicationId);
            return Ok(documents);
        }

        [HttpGet("check-mandatory/{applicationId}")]
        public async Task<IActionResult> CheckMandatoryDocuments(int applicationId)
        {
            var result = await _documentService.AreMandatoryDocumentsUploadedAsync(applicationId);
            return Ok(new { AllMandatoryDocumentsUploaded = result });
        }
    }
}
