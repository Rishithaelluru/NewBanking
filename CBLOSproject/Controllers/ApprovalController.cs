using CBLOSproject.Services;
using CBLOSproject.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CBLOSproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;
        private readonly ICreditEvaluationService _creditEvaluationService;
        private readonly IDocumentService _documentService;

        public ApprovalController(
            IApprovalService approvalService,
            ICreditEvaluationService creditEvaluationService,
            IDocumentService documentService)
        {
            _approvalService = approvalService;
            _creditEvaluationService = creditEvaluationService;
            _documentService = documentService;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessLoan(int applicationId, int approverId, string comments)
        {
            if (applicationId <= 0 || approverId <= 0)
            {
                return BadRequest("Invalid Application ID or Approver ID.");
            }

            var evaluation = await _creditEvaluationService.GetEvaluationByIdAsync(applicationId);
            if (evaluation == null)
                return NotFound("Credit evaluation not found for this application.");

            var result = await _approvalService.ProcessLoanAsync(applicationId, approverId, comments, evaluation.CreditScore);

            if (!result)
            {
                return BadRequest("Loan processing failed. Please check your input and try again.");
            }

            string status = evaluation.CreditScore >= 700 ? "approved" : "rejected";
            return Ok(new
            {
                Message = $"Loan {status} successfully based on credit score ({evaluation.CreditScore}).",
                CreditScore = evaluation.CreditScore,
                Status = status
            });
        }

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveLoan(int applicationId, int approverId, string comments)
        {
            if (applicationId <= 0 || approverId <= 0)
            {
                return BadRequest("Invalid Application ID or Approver ID.");
            }

            var evaluation = await _creditEvaluationService.GetEvaluationByIdAsync(applicationId);
            if (evaluation == null)
                return NotFound("Credit evaluation not found for this application.");

            var documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(applicationId);

            var request = new ApprovalRequestDto
            {
                ApplicationId = applicationId,
                ApproverId = approverId,
                Comments = comments,
                CreditScore = evaluation.CreditScore,
                RiskScore = evaluation.RiskScore,
                DocumentsSubmitted = documentsSubmitted
            };

            var result = await _approvalService.ApproveLoanAsync(request);

            if (!result)
            {
                return BadRequest("Loan approval failed. Please check your input and try again.");
            }

            return Ok(new
            {
                Message = "Loan approval processed successfully.",
                DocumentsSubmitted = documentsSubmitted
            });
        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectLoan(int applicationId, int approverId, string comments)
        {
            if (applicationId <= 0 || approverId <= 0)
            {
                return BadRequest("Invalid Application ID or Approver ID.");
            }

            if (string.IsNullOrWhiteSpace(comments))
            {
                return BadRequest("Comments are required for loan rejection.");
            }

            var result = await _approvalService.RejectLoanAsync(applicationId, approverId, comments);
            
            if (!result)
            {
                return BadRequest("Loan rejection failed. Please check your input and try again.");
            }

            return Ok("Loan rejection processed successfully.");
        }

        [HttpGet("status/{applicationId}")]
        public async Task<IActionResult> ViewApprovalStatus(int applicationId)
        {
            if (applicationId <= 0)
            {
                return BadRequest("Invalid Application ID.");
            }

            var approvalStatus = await _approvalService.ViewApprovalStatusAsync(applicationId);
            
            if (approvalStatus == null)
            {
                return NotFound("No approval information found for this application.");
            }

            return Ok(approvalStatus);
        }
    }
}
