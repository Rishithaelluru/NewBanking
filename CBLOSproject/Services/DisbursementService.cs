using CBLOSproject.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CBLOSproject.Services
{
    public class DisbursementService : IDisbursementService
    {
        private readonly BankingContext _dbContext;

        public DisbursementService(BankingContext dbContext)
        {
            _dbContext = dbContext;
        }

        public decimal GetLoanAmountByApplicationId(int applicationId)
        {
            var connection = _dbContext.Database.GetDbConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT LoanAmount FROM LoanApplications WHERE ApplicationId = {applicationId}";
            var result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                throw new Exception($"Application with ID {applicationId} not found.");

            return Convert.ToDecimal(result);
        }

        public Disbursement AddDisbursement(Disbursement disbursement)
        {
            var approval = _dbContext.Approvals
                .Where(a => a.ApplicationId == disbursement.ApplicationId)
                .OrderByDescending(a => a.ApprovalLevel)
                .FirstOrDefault();

            if (approval == null || approval.ApprovalStatus != ApprovalStatus.Approved)
            {
                disbursement.IsProcessed = false;
                throw new InvalidOperationException(
                    $"Disbursement is not possible for Application ID {disbursement.ApplicationId} as it is not approved.");
            }

            var (monthlyPayment, years, totalAmount, _) = CalculateRepayment(disbursement.DisbursedAmount);
            disbursement.RepaymentSchedule = monthlyPayment.ToString("F2");

            // ✅ Set IsProcessed to true since approval is confirmed
            disbursement.IsProcessed = true;

            _dbContext.Disbursements.Add(disbursement);
            _dbContext.SaveChanges();

            return disbursement;
        }




        public (decimal monthlyPayment, int years, decimal totalAmount, decimal totalInterest) CalculateRepayment(decimal amount)
        {
            decimal interestRate;
            int years;

            if (amount < 500000)
            {
                interestRate = 0.05m;
                years = 3;
            }
            else if (amount > 1000000 && amount < 1500000)
            {
                interestRate = 0.10m;
                years = 10;
            }
            else
            {
                interestRate = 0.08m;
                years = 5;
            }

            int totalMonths = years * 12;
            decimal monthlyInterest = amount * interestRate;
            decimal totalInterest = monthlyInterest * totalMonths;
            decimal totalAmount = amount + totalInterest;
            decimal monthlyPayment = totalAmount / totalMonths;

            return (monthlyPayment, years, totalAmount, totalInterest);
        }

        public string GenerateDisbursementReport()
        {
            var disbursements = _dbContext.Disbursements.ToList();
            if (!disbursements.Any())
                return "No disbursements found.";

            var report = new StringBuilder();
            foreach (var d in disbursements)
            {
                var (monthlyPayment, years, totalAmount, totalInterest) = CalculateRepayment(d.DisbursedAmount);
                int numberOfPayments = years * 12;

                report.AppendLine($"Application ID: {d.ApplicationId}");
                report.AppendLine($"Disbursed Amount: {d.DisbursedAmount:C}");
                report.AppendLine($"Interest Amount: {totalInterest:C}");
                report.AppendLine($"Number of Payments: {numberOfPayments} times");
                report.AppendLine($"Repayment Duration: {years} years");
                report.AppendLine($"Processed: {(d.IsProcessed ? "Yes" : "No")}");
                report.AppendLine("--------------------------------------------------");
            }

            return report.ToString();
        }

        public object GenerateDisbursementReportById(int disbursementId)
        {
            var d = _dbContext.Disbursements.FirstOrDefault(x => x.DisbursementId == disbursementId);
            if (d == null)
            {
                return new { Message = $"Disbursement with ID {disbursementId} not found." };
            }

            var (monthly, years, total, interest) = CalculateRepayment(d.DisbursedAmount);

            return new
            {
                DisbursementId = d.DisbursementId,
                ApplicationId = d.ApplicationId,
                DisbursedAmount = d.DisbursedAmount,
                TotalInterest = interest,
                TotalAmountWithInterest = total,
                MonthlyPayment = monthly,
                RepaymentYears = years,
                IsProcessed = d.IsProcessed,
                Message = $"Pay {monthly:C} per month for {years} years"
            };
        }

        public bool UpdateDisbursement(int id, Disbursement updated)
        {
            var existing = _dbContext.Disbursements.FirstOrDefault(d => d.DisbursementId == id);
            if (existing == null) return false;

            existing.ApplicationId = updated.ApplicationId;
            existing.DisbursedAmount = updated.DisbursedAmount;
            existing.DisbursementDate = updated.DisbursementDate;
            existing.RepaymentSchedule = CalculateRepayment(updated.DisbursedAmount).monthlyPayment.ToString("F2");

            // ✅ Re-evaluate approval status
            var approval = _dbContext.Approvals
                .FirstOrDefault(a => a.ApplicationId == updated.ApplicationId);
            existing.IsProcessed = approval != null && approval.ApprovalStatus == ApprovalStatus.Approved;

            _dbContext.SaveChanges();
            return true;
        }

        public bool DeleteDisbursement(int id)
        {
            var disbursement = _dbContext.Disbursements.FirstOrDefault(d => d.DisbursementId == id);
            if (disbursement == null) return false;

            _dbContext.Disbursements.Remove(disbursement);
            _dbContext.SaveChanges();
            return true;
        }

        public (string status, int level) EvaluateApproval(int creditScore, int riskScore, bool documentsSubmitted)
        {
            if (creditScore > 700 && riskScore < 2)
            {
                return documentsSubmitted ? ("Approved", 2) : ("Pending", 1);
            }
            else if (creditScore < 700 && riskScore > 4)
            {
                return documentsSubmitted ? ("Pending", 1) : ("Rejected", 2);
            }

            return ("Pending", 1);
        }
    }
}
