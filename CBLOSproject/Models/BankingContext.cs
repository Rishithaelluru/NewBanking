namespace CBLOSproject.Models;

using CBLOSproject.Models;
using CorporateBankLoan.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

public class BankingContext : IdentityDbContext<ApplicationUser>

{
    public BankingContext(DbContextOptions<BankingContext> options)
        : base(options)
    {
    }

    public DbSet<LoanApplication> LoanApplications { get; set; }
    public DbSet<CreditEvaluation> CreditEvaluations { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<Approval> Approvals { get; set; }
    public DbSet<Disbursement> Disbursements { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enum conversions
        modelBuilder.Entity<LoanApplication>()
            .Property(l => l.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Approval>()
            .Property(a => a.ApprovalStatus)
            .HasConversion<string>();

        modelBuilder.Entity<UserProfile>()
                        .Property(u => u.Role)
                        .HasConversion<string>();


        // Relationships
        modelBuilder.Entity<CreditEvaluation>()
            .HasOne(ce => ce.LoanApplication)
        .WithMany(la => la.CreditEvaluations)
        .HasForeignKey(ce => ce.ApplicationId);

        modelBuilder.Entity<Document>()
            .HasOne(d => d.LoanApplication)
        .WithMany(la => la.Documents)
        .HasForeignKey(d => d.ApplicationId);

        modelBuilder.Entity<Approval>()
            .HasOne(a => a.LoanApplication)
        .WithMany(la => la.Approvals)
        .HasForeignKey(a => a.ApplicationId);

        modelBuilder.Entity<Disbursement>()
            .HasOne(d => d.LoanApplication)
            .WithMany(la => la.Disbursements)
           .HasForeignKey(d => d.ApplicationId);


        modelBuilder.Entity<UserProfile>()
                        .HasOne(up => up.IdentityUser)
                        .WithMany()
                        .HasForeignKey(up => up.IdentityUserId)
                        .OnDelete(DeleteBehavior.Cascade);

    }
}

