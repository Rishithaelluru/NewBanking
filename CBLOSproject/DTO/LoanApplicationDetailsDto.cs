namespace CBLOSproject.DTO
{
    public class LoanApplicationDetailsDto
    {
        public int ApplicationId { get; set; }
        public string CompanyName { get; set; }
        public string LoanType { get; set; }
        public decimal LoanAmount { get; set; }
        public string Status { get; set; }
        public DateTime SubmissionDate { get; set; }

        public List<CreditEvaluationDto> CreditEvaluations { get; set; }
        public List<DocumentDto> Documents { get; set; }
        public List<ApprovalDto> Approvals { get; set; }
        public List<DisbursementDto> Disbursements { get; set; }
    }


    public class DocumentDto
    {
        public string DocumentType { get; set; }
        
    }

    public class ApprovalDto
    {
        public int ApprovalLevel { get; set; }
        public string Status { get; set; }
        public string Comments { get; set; }
        public DateTime ApprovalDate { get; set; }
    }

    public class DisbursementDto
    {
        public decimal DisbursedAmount { get; set; }
        public DateTime DisbursementDate { get; set; }
        public string RepaymentSchedule { get; set; }
        
    }
}
