using CBLOSproject.Models;
using CBLOSproject.Services;
using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisbursementController : ControllerBase
    {
        private readonly IDisbursementService _service;

        public DisbursementController(IDisbursementService service)
        {
            _service = service;
        }

        [HttpPost("trackDisbursement/{applicationId}")]
        public IActionResult TrackDisbursement(int applicationId)
        {
            try
            {
                decimal loanAmount = _service.GetLoanAmountByApplicationId(applicationId);

                var disbursement = new Disbursement
                {
                    ApplicationId = applicationId,
                    DisbursedAmount = loanAmount,
                    DisbursementDate = DateTime.Now
                };

                var result = _service.AddDisbursement(disbursement);
                var (monthly, years, total, interest) = _service.CalculateRepayment(loanAmount);

                var response = new
                {
                    result.DisbursementId,
                    result.ApplicationId,
                    result.DisbursedAmount,
                    result.DisbursementDate,
                    MonthlyPayment = monthly.ToString("F2"),
                    TotalAmountWithInterest = total.ToString("F2"),
                    TotalInterest = interest.ToString("F2"),
                    RepaymentMessage = $"Pay {monthly:C} per month for {years} years"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        //[HttpGet("generateDisbursementReport")]
        //public IActionResult GenerateDisbursementReport()
        //{
        //    var report = _service.GenerateDisbursementReport();
        //    return Ok(new { Report = report });
        //}

        [HttpGet("generateDisbursementReport/{disbursementId}")]
        public IActionResult GenerateDisbursementReportById(int disbursementId)
        {
            var report = _service.GenerateDisbursementReportById(disbursementId);
            return Ok(report);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Disbursement updated)
        {
            var success = _service.UpdateDisbursement(id, updated);
            if (!success)
                return NotFound(new { Message = $"Disbursement with ID {id} not found." });

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.DeleteDisbursement(id);
            if (!success)
                return NotFound(new { Message = $"Disbursement with ID {id} not found." });

            return Ok(new { Message = $"Disbursement {id} deleted successfully." });
        }
    }
}
