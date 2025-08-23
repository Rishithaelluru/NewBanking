using CBLOSproject.DTO;
using CBLOSproject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    public class CreditEvaluationController : ControllerBase

    {

        private readonly ICreditEvaluationService _creditEvaluationService;

        public CreditEvaluationController(ICreditEvaluationService creditEvaluationService)

        {

            _creditEvaluationService = creditEvaluationService;

        }

        [HttpPost("evaluate")]

        public IActionResult EvaluateCredit([FromQuery] int applicationId)

        {

            var evaluation = _creditEvaluationService.EvaluateApplication(applicationId);

            if (evaluation == null)

                return NotFound("Loan application not found.");

            var dto = new CreditEvaluationResponseDto

            {

                EvaluationId = evaluation.EvaluationId,

                ApplicationId = evaluation.ApplicationId,

                RiskScore = evaluation.RiskScore,

                CreditScore = evaluation.CreditScore,

                EvaluationDate = evaluation.EvaluationDate

            };

            return Ok(dto);

        }


        [HttpGet("{id}")]

        public IActionResult GetEvaluationDetails(int id)

        {

            var evaluation = _creditEvaluationService.GetEvaluationById(id);

            if (evaluation == null)

                return NotFound();

            var dto = new CreditEvaluationResponseDto

            {

                EvaluationId = evaluation.EvaluationId,

                ApplicationId = evaluation.ApplicationId,

                RiskScore = evaluation.RiskScore,

                CreditScore = evaluation.CreditScore,

                EvaluationDate = evaluation.EvaluationDate

            };

            return Ok(dto);

        }


    }

}

