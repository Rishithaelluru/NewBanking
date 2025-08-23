using CBLOSproject.Models;

using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace CBLOSproject.Models

{

    public class LoanApplication

    {

        [Key]

        public int ApplicationId { get; set; }

        [Required]

        [MaxLength(100)]

        public string CompanyName { get; set; }

        [Required]

        [MaxLength(50)]

        public string LoanType { get; set; }

        [Column(TypeName = "decimal(18,2)")]

        public decimal LoanAmount { get; set; }

        [Required]

        public LoanStatus Status { get; set; }

        [DataType(DataType.Date)]

        public DateTime SubmissionDate { get; set; }

        public ICollection<CreditEvaluation> CreditEvaluations { get; set; }

        public ICollection<Document> Documents { get; set; }

        public ICollection<Approval> Approvals { get; set; }

        public ICollection<Disbursement> Disbursements { get; set; }

        public enum LoanStatus

        {

            Pending,

            Approved,

            Rejected

        }

    }

}
