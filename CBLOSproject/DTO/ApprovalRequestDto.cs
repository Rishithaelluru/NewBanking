namespace CBLOSproject.DTO
{
    public class ApprovalRequestDto
    {
        public int ApplicationId { get; set; }
        public int ApproverId { get; set; }
        public string Comments { get; set; }
        public int CreditScore { get; set; }
        public decimal RiskScore { get; set; }
        public bool DocumentsSubmitted { get; set; }
    }
}
