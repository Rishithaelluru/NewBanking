

using CBLOSproject.Models;
using CBLOSproject.Services;
using Microsoft.EntityFrameworkCore;

namespace CBLOSproject.Services

{

    public class CreditEvaluationService : ICreditEvaluationService

    {

        private readonly BankingContext _context;

        public CreditEvaluationService(BankingContext context)

        {

            _context = context;

        }

        public CreditEvaluation EvaluateApplication(int applicationId)

        {

            var application = _context.LoanApplications

                .FirstOrDefault(a => a.ApplicationId == applicationId);

            if (application == null) return null;

            var pastApplications = _context.LoanApplications

                .Where(a => a.CompanyName == application.CompanyName && a.ApplicationId != applicationId)

                .ToList();

            int creditScore = CalculateCreditScoreFromHistory(pastApplications);

            decimal riskScore = CalculateRiskScore(creditScore);

            var evaluation = new CreditEvaluation

            {

                ApplicationId = applicationId,

                CreditScore = creditScore,

                RiskScore = riskScore,

                EvaluationDate = DateTime.Now

            };

            _context.CreditEvaluations.Add(evaluation);

            _context.SaveChanges();

            return evaluation;

        }

        // In ICreditEvaluationService


        // In CreditEvaluationService

        public CreditEvaluation GetEvaluationById(int evaluationId)

        {

            return _context.CreditEvaluations

                .Include(e => e.LoanApplication)

                .FirstOrDefault(e => e.EvaluationId == evaluationId);

        }


        public IEnumerable<CreditEvaluation> GetAllEvaluations()

        {

            return _context.CreditEvaluations

                .Include(e => e.LoanApplication)

                .ToList();

        }

        private int CalculateCreditScoreFromHistory(List<LoanApplication> history)

        {

            int score = 750;

            if (!history.Any())

            {

                score -= 100; // No history = higher risk

            }

            else

            {

                foreach (var app in history)

                {

                    if (app.LoanAmount > 1000000) score -= 20;

                    if (app.LoanType.ToLower() == "high risk") score -= 30;

                    if (app.LoanType.ToLower() == "secured") score += 10;

                    var monthsSinceSubmission = (DateTime.Now - app.SubmissionDate).Days / 30;

                    if (monthsSinceSubmission > 12) score += 5;

                }

                // Bonus for having multiple applications

                if (history.Count >= 3) score += 20;

            }

            return Math.Clamp(score, 300, 850);

        }

        private decimal CalculateRiskScore(int creditScore)

        {

            return Math.Round((850 - creditScore) / 55.0m, 2);

        }
        public async Task<CreditEvaluation> GetEvaluationByIdAsync(int applicationId)
        {
            return await _context.CreditEvaluations
                .Include(e => e.LoanApplication)
                .FirstOrDefaultAsync(e => e.ApplicationId == applicationId);
        }


    }

}

