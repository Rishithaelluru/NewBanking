using CBLOSproject.DTO;
using CBLOSproject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static CBLOSproject.Models.LoanApplication;

public class LoanApplicationService : ILoanApplicationService
{
    private readonly BankingContext _context;
    private readonly ILogger<LoanApplicationService> _logger;

    public LoanApplicationService(BankingContext context, ILogger<LoanApplicationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<LoanApplicationResponseDto> SubmitApplicationAsync(LoanApplicationRequestDto request)
    {
        try
        {
            var application = new LoanApplication
            {
                CompanyName = request.CompanyName,
                LoanType = request.LoanType,
                LoanAmount = request.LoanAmount,
                Status = LoanStatus.Pending,
                SubmissionDate = DateTime.UtcNow
            };

            _context.LoanApplications.Add(application);
            await _context.SaveChangesAsync();

            return new LoanApplicationResponseDto
            {
                ApplicationId = application.ApplicationId,
                Status = application.Status.ToString(),
                SubmissionDate = application.SubmissionDate
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving LoanApplication for {Company}", request.CompanyName);
            throw;
        }
    }

    public async Task<LoanApplicationStatusDto> TrackApplicationStatusAsync(int applicationId)
    {
        var application = await _context.LoanApplications
            .Include(a => a.CreditEvaluations)
            .Include(a => a.Documents)
            .Include(a => a.Approvals)
            .Include(a => a.Disbursements)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

        if (application == null) return null;

        var status = EvaluateLoanApplicationStatus(application);

        return new LoanApplicationStatusDto
        {
            ApplicationId = application.ApplicationId,
            Status = status
        };
    }

    public async Task<LoanApplicationDetailsDto> ViewApplicationDetailsAsync(int applicationId)
    {
        var application = await _context.LoanApplications
            .Include(a => a.CreditEvaluations)
            .Include(a => a.Documents)
            .Include(a => a.Approvals)
            .Include(a => a.Disbursements)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

        if (application == null) return null;

        var status = EvaluateLoanApplicationStatus(application);

        return new LoanApplicationDetailsDto
        {
            ApplicationId = application.ApplicationId,
            CompanyName = application.CompanyName,
            LoanType = application.LoanType,
            LoanAmount = application.LoanAmount,
            Status = status,
            SubmissionDate = application.SubmissionDate,

            CreditEvaluations = application.CreditEvaluations?.Take(1).Select(c => new CreditEvaluationDto
            {
                ApplicationId = application.ApplicationId,
                CreditScore = c.CreditScore,
                RiskScore = c.RiskScore
            }).ToList(),

            Documents = application.Documents?.Select(d => new DocumentDto
            {
                DocumentType = d.DocumentType
            }).ToList(),

            Approvals = application.Approvals?.Take(1).Select(a => new ApprovalDto
            {
                ApprovalLevel = a.ApprovalLevel,
                Status = a.ApprovalStatus.ToString(),
                Comments = a.Comments,
                ApprovalDate = a.ApprovalDate
            }).ToList(),

            Disbursements = application.Approvals?.FirstOrDefault()?.ApprovalStatus == ApprovalStatus.Rejected
                ? new List<DisbursementDto>()
                : application.Disbursements?.Take(1).Select(d => new DisbursementDto
                {
                    DisbursedAmount = d.DisbursedAmount,
                    DisbursementDate = d.DisbursementDate,
                    RepaymentSchedule = d.RepaymentSchedule
                }).ToList()
        };
    }

    public async Task<bool> DeleteApplicationAsync(int applicationId)
    {
        var application = await _context.LoanApplications.FindAsync(applicationId);
        if (application == null) return false;

        _context.LoanApplications.Remove(application);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<LoanApplicationResponseDto> UpdateApplicationAsync(int applicationId, LoanApplicationRequestDto updatedRequest)
    {
        var application = await _context.LoanApplications.FindAsync(applicationId);
        if (application == null) return null;

        application.CompanyName = updatedRequest.CompanyName;
        application.LoanType = updatedRequest.LoanType;
        application.LoanAmount = updatedRequest.LoanAmount;

        await _context.SaveChangesAsync();

        return new LoanApplicationResponseDto
        {
            ApplicationId = application.ApplicationId,
            Status = application.Status.ToString(),
            SubmissionDate = application.SubmissionDate
        };
    }

    private string EvaluateLoanApplicationStatus(LoanApplication application)
    {
        string creditStatus = null;
        bool hasDocuments = false;
        string approvalStatus = null;
        bool hasDisbursement = false;

        if (application.CreditEvaluations?.Any() == true)
        {
            var credit = application.CreditEvaluations.First();
            creditStatus = (credit.CreditScore > 700 && credit.RiskScore < 2) ? "Passed" : "Failed";
        }

        hasDocuments = application.Documents?.Any() == true;

        if (application.Approvals?.Any() == true)
        {
            var approval = application.Approvals.First();
            approvalStatus = approval.ApprovalStatus == ApprovalStatus.Approved ? "Approve" : "Reject";

            if (approvalStatus == "Reject")
            {
                return LoanStatus.Rejected.ToString();
            }
        }

        hasDisbursement = application.Disbursements?.Any() == true;

        if (creditStatus == "Passed" || hasDocuments || approvalStatus == "Approve" || hasDisbursement)
            return LoanStatus.Approved.ToString();

        if (creditStatus == "Failed")
            return LoanStatus.Rejected.ToString();

        return LoanStatus.Pending.ToString();
    }
}