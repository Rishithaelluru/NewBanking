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

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveLoan(int applicationId, int approverId, string comments)
        {
            var evaluation =  _creditEvaluationService.GetEvaluationById(applicationId);
            if (evaluation == null)
                return NotFound("Credit evaluation not found for this application.");

            var documentsSubmitted = await _documentService.AreMandatoryDocumentsUploadedAsync(applicationId);

            var request = new ApprovalRequestDto
            {
                ApplicationId = applicationId,
                ApproverId = approverId,
                Comments = comments,
                CreditScore = evaluation.CreditScore,
                RiskScore = (int)evaluation.RiskScore,
                DocumentsSubmitted = documentsSubmitted
            };

            var result = await _approvalService.ApproveLoanAsync(request);

            return Ok(new
            {
                Message = result ? "Loan approval processed successfully." : "Loan approval failed.",
                DocumentsSubmitted = documentsSubmitted
            });
        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectLoan(int applicationId, int approverId, string comments)
        {
            var result = await _approvalService.RejectLoanAsync(applicationId, approverId, comments);
            return result ? Ok("Loan rejection processed successfully.") : BadRequest("Loan rejection failed.");
        }

        [HttpGet("status/{applicationId}")]
        public async Task<IActionResult> ViewApprovalStatus(int applicationId)
        {
            var approvalStatus = await _approvalService.ViewApprovalStatusAsync(applicationId);
            return approvalStatus != null ? Ok(approvalStatus) : NotFound("Approval status not found.");
        }
    }
}
