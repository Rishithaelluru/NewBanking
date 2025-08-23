public class ApprovalStatusDto
{
    public int ApprovalId { get; set; }
    public int ApplicationId { get; set; }
    public int ApprovalLevel { get; set; }
    public string ApprovalStatus { get; set; }
    public string Comments { get; set; }
    public DateTime ApprovalDate { get; set; }
    public int CreditScore { get; set; }
    public decimal RiskScore { get; set; }
    public bool DocumentsSubmitted { get; set; } // ✅ Add this
}
