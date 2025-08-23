namespace CBLOSproject.DTO
{
    public class CreditEvaluationResponseDto
    {
        public int EvaluationId { get; set; }
        public int ApplicationId { get; set; }
        public decimal RiskScore { get; set; }
        public int CreditScore { get; set; }
        public DateTime EvaluationDate { get; set; }
    }
}
