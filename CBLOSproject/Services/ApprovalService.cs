using CBLOSproject.DTO;
using CBLOSproject.Models;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace CBLOSproject.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly BankingContext _context;
        private readonly IDocumentService _documentService;
        public ApprovalService(BankingContext context, IDocumentService documentService)
        {
            _context = context;
            _documentService = documentService;
        }
        public async Task<bool> ApproveLoanAsync(ApprovalRequestDto request)
        {
            bool documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(request.ApplicationId);
            string status;
            int level;
            if (request.CreditScore > 700 && request.RiskScore < 2)
            {
                status = documentsSubmitted ? "Approved" : "Pending";
                level = documentsSubmitted ? 2 : 1;
            }
            else if (request.CreditScore < 700 && request.RiskScore > 4)
            {
                status = documentsSubmitted ? "Pending" : "Rejected";
                level = documentsSubmitted ? 1 : 2;
            }
            else
            {
                status = "Pending";
                level = 1;
            }
            var approval = new Approval
            {
                ApplicationId = request.ApplicationId,
                ApproverId = request.ApproverId,
                ApprovalLevel = level,
                ApprovalStatus = Enum.Parse<ApprovalStatus>(status),
                Comments = request.Comments,
                ApprovalDate = DateTime.Now,
             
            };
            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> RejectLoanAsync(int applicationId, int approverId, string comments)
        {
            var approval = new Approval
            {
                ApplicationId = applicationId,
                ApproverId = approverId,
                ApprovalLevel = 2,
                ApprovalStatus = ApprovalStatus.Rejected,
                Comments = comments,
                ApprovalDate = DateTime.Now,
                
            };
            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ApprovalStatusDto> ViewApprovalStatusAsync(int applicationId)
        {
            var approval = await _context.Approvals.FirstOrDefaultAsync(a => a.ApplicationId == applicationId);
            var evaluation = await _context.CreditEvaluations.FirstOrDefaultAsync(e => e.ApplicationId == applicationId);
            bool documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(applicationId);
            if (approval == null || evaluation == null)
                return null;
            return new ApprovalStatusDto
            {
                ApprovalId = approval.ApprovalId,
                ApplicationId = approval.ApplicationId,
                ApprovalLevel = approval.ApprovalLevel,
                ApprovalStatus = approval.ApprovalStatus.ToString(),
                Comments = approval.Comments,
                ApprovalDate = approval.ApprovalDate,
                CreditScore = evaluation.CreditScore,
                RiskScore = evaluation.RiskScore,
                DocumentsSubmitted = documentsSubmitted
            };
        }
    }
}

