using CBLOSproject.Models;
using System;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

public class Document

{

    [Key]

    public int DocumentId { get; set; }

    [ForeignKey("LoanApplication")]

    public int ApplicationId { get; set; }

    public LoanApplication LoanApplication { get; set; }

    [Required]

    [MaxLength(50)]

    public string DocumentType { get; set; }

    [Required]

    [MaxLength(255)]

    public string FilePath { get; set; }

    [DataType(DataType.Date)]

    public DateTime UploadDate { get; set; }

    public bool IsValid { get; set; }



}

