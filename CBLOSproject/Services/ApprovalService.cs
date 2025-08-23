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
        public async Task<bool> ProcessLoanAsync(int applicationId, int approverId, string comments, int creditScore)
        {
            bool documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(applicationId);
            string status;
            int level;

            // New logic: Credit score >= 700 = Approved, < 700 = Rejected
            if (creditScore >= 700)
            {
                status = "Approved";
                level = 2;
            }
            else
            {
                status = "Rejected";
                level = 2;
            }

            var approval = new Approval
            {
                ApplicationId = applicationId,
                ApproverId = approverId,
                ApprovalLevel = level,
                ApprovalStatus = Enum.Parse<ApprovalStatus>(status),
                Comments = comments,
                ApprovalDate = DateTime.Now,
            };

            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ApproveLoanAsync(ApprovalRequestDto request)
        {
            // Validate input
            if (request.ApplicationId <= 0 || request.ApproverId <= 0)
            {
                return false;
            }

            bool documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(request.ApplicationId);
            string status;
            int level;
            
            if (request.CreditScore > 700 && request.RiskScore < 3)
            {
                status = documentsSubmitted ? "Approved" : "Pending";
                level = documentsSubmitted ? 2 : 1;
            }
            else if (request.CreditScore < 700 && request.RiskScore > 3)
            {
                // Always reject if credit score is low and risk score is high
                status = "Rejected";
                level = 2;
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
            // Validate input
            if (applicationId <= 0 || approverId <= 0 || string.IsNullOrWhiteSpace(comments))
            {
                return false;
            }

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
            
            // If no approval exists yet, return a pending status
            if (approval == null)
            {
                return new ApprovalStatusDto
                {
                    ApprovalId = 0,
                    ApplicationId = applicationId,
                    ApprovalLevel = 0,
                    ApprovalStatus = "Pending",
                    Comments = "No approval decision made yet",
                    ApprovalDate = DateTime.Now,
                    CreditScore = evaluation?.CreditScore ?? 0,
                    RiskScore = evaluation?.RiskScore ?? 0,
                    DocumentsSubmitted = documentsSubmitted
                };
            }
            
            // If no credit evaluation exists, return null
            if (evaluation == null)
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

