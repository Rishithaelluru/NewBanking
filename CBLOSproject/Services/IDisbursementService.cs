using CBLOSproject.Models;

namespace CBLOSproject.Services
{
    public interface IDisbursementService
    {
        Disbursement AddDisbursement(Disbursement disbursement);
        (decimal monthlyPayment, int years, decimal totalAmount, decimal totalInterest) CalculateRepayment(decimal amount);
        string GenerateDisbursementReport();
        object GenerateDisbursementReportById(int disbursementId);
        bool UpdateDisbursement(int id, Disbursement updated);
        bool DeleteDisbursement(int id);
        decimal GetLoanAmountByApplicationId(int applicationId);
        (string status, int level) EvaluateApproval(int creditScore, int riskScore, bool documentsSubmitted);
    }
}
