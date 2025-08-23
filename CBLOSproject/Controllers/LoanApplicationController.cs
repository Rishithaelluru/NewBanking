using CBLOSproject.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CBLOSproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanApplicationController : ControllerBase
    {
        private readonly ILoanApplicationService _loanService;
        private readonly ILogger<LoanApplicationController> _logger;

        public LoanApplicationController(ILoanApplicationService loanService, ILogger<LoanApplicationController> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitApplication([FromBody] LoanApplicationRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var result = await _loanService.SubmitApplicationAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting application for {Company}", request.CompanyName);
                return StatusCode(500, new { message = "Failed to submit application." });
            }
        }

        [HttpGet("status/{applicationId:int}")]
        public async Task<IActionResult> TrackApplicationStatus(int applicationId)
        {
            var result = await _loanService.TrackApplicationStatusAsync(applicationId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("details/{applicationId:int}")]
        public async Task<IActionResult> ViewApplicationDetails(int applicationId)
        {
            var result = await _loanService.ViewApplicationDetailsAsync(applicationId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("delete/{applicationId:int}")]
        public async Task<IActionResult> DeleteApplication(int applicationId)
        {
            var success = await _loanService.DeleteApplicationAsync(applicationId);
            if (!success) return NotFound();
            return Ok(new { message = "Application deleted successfully." });
        }

        [HttpPut("update/{applicationId:int}")]
        public async Task<IActionResult> UpdateApplication(int applicationId, [FromBody] LoanApplicationRequestDto updatedRequest)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _loanService.UpdateApplicationAsync(applicationId, updatedRequest);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}