using CBLOSproject.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Approval
{
    [Key]
    public int ApprovalId { get; set; }

    [ForeignKey("LoanApplication")]
    public int ApplicationId { get; set; }

    public LoanApplication LoanApplication { get; set; }

    [Required]
    public int ApproverId { get; set; }

    public int ApprovalLevel { get; set; }

    [Required]
    public ApprovalStatus ApprovalStatus { get; set; }

    public string Comments { get; set; }

    [DataType(DataType.Date)]
    public DateTime ApprovalDate { get; set; }



}

public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected
}
