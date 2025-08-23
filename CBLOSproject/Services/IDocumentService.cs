using CBLOSproject.Models;

namespace CBLOSproject.Services
{
    public interface IDocumentService
    {



        Task<(bool Success, string Message)> UploadDocumentAsync(IFormFile file, int applicationId, string documentType);

        Task<bool> ValidateDocumentAsync(int documentId);
        Task<IEnumerable<Document>> ViewUploadedDocumentsAsync(int applicationId);
        Task<bool> AreMandatoryDocumentsUploadedAsync(int applicationId);


    }
}
