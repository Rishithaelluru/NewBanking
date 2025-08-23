using CBLOSproject.Models;
using Microsoft.EntityFrameworkCore;

namespace CBLOSproject.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IWebHostEnvironment _env;
        private readonly BankingContext _context;

        private readonly HashSet<string> _mandatoryDocumentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "PAN Card",
            "Financial Statements",
            "Collateral Proof",
            "Tax Records"
        };

        private readonly HashSet<string> _optionalDocumentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Aadhaar Card",
            "Address Proof"
        };

        public DocumentService(IWebHostEnvironment env, BankingContext context)
        {
            _env = env;
            _context = context;
        }

        public async Task<(bool Success, string Message)> UploadDocumentAsync(IFormFile file, int applicationId, string documentType)
        {
            const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };

            if (file == null || file.Length == 0)
                return (false, "No file provided.");

            if (file.Length > MaxFileSize)
                return (false, "The size of the document should be lesser than 5MB.");

            if (!_mandatoryDocumentTypes.Contains(documentType) && !_optionalDocumentTypes.Contains(documentType))
                return (false, "Invalid document type.");

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
                return (false, "The document should be within pdf, jpg, jpeg, png extensions.");

            // ✅ Check for duplicate document type

            bool alreadyUploaded = await _context.Documents
                .AnyAsync(d => d.ApplicationId == applicationId &&
                               d.DocumentType.ToLower() == documentType.ToLower());

            if (alreadyUploaded)
                return (false, "Document already exists.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, Guid.NewGuid() + extension);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                ApplicationId = applicationId,
                DocumentType = documentType,
                FilePath = filePath,
                UploadDate = DateTime.UtcNow,
                IsValid = false
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return (true, "Document uploaded successfully.");
        }



        public async Task<bool> ValidateDocumentAsync(int documentId)
        {
            var document = await _context.Documents.FindAsync(documentId);
            if (document == null)
                return false;

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(document.FilePath).ToLower();

            if (!allowedExtensions.Contains(extension))
                return false;

            document.IsValid = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Document>> ViewUploadedDocumentsAsync(int applicationId)
        {
            return await _context.Documents
                .Where(d => d.ApplicationId == applicationId)
                .ToListAsync();
        }

        public async Task<bool> AreMandatoryDocumentsUploadedAsync(int applicationId)
        {
            var uploadedTypes = await _context.Documents
                .Where(d => d.ApplicationId == applicationId)
                .Select(d => d.DocumentType)
                .ToListAsync();

            return _mandatoryDocumentTypes.All(type =>
                uploadedTypes.Any(uploaded =>
                    string.Equals(uploaded, type, StringComparison.OrdinalIgnoreCase)));
        }

    }
}