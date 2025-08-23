using CBLOSproject.Models;
using System;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

public class CreditEvaluation

{

    [Key]

    public int EvaluationId { get; set; }

    [ForeignKey("LoanApplication")]

    public int ApplicationId { get; set; }

    public LoanApplication LoanApplication { get; set; }

    [Column(TypeName = "decimal(5,2)")]

    public decimal RiskScore { get; set; }

    public int CreditScore { get; set; }

    [DataType(DataType.Date)]

    public DateTime EvaluationDate { get; set; }

}

