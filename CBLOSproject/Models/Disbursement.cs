using CBLOSproject.Models;
using System;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

public class Disbursement

{

    [Key]

    public int DisbursementId { get; set; }

    [ForeignKey("LoanApplication")]

    public int ApplicationId { get; set; }

    public LoanApplication LoanApplication { get; set; }

    [Column(TypeName = "decimal(18,2)")]

    public decimal DisbursedAmount { get; set; }

    [DataType(DataType.Date)]

    public DateTime DisbursementDate { get; set; }

    public string RepaymentSchedule { get; set; }

    public bool IsProcessed { get; set; }

}

