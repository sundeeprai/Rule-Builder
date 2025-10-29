using Microsoft.EntityFrameworkCore;
using RuleBuilder.Entities;

namespace RuleBuilder.Data.Context;

public class RuleBuilderDbContext : DbContext
{
    public RuleBuilderDbContext(DbContextOptions<RuleBuilderDbContext> options)
        : base(options) { }

    public DbSet<Rule> Rules { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<TransactionLine> TransactionLines { get; set; }
    public DbSet<RuleExecutionLog> RuleExecutionLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.RuleJson).IsRequired();
            entity.Property(e => e.UpdateJson);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(100);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreateAt).IsRequired();
            entity.Property(e => e.UpdateAt);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Market).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TransactionType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TransactionDate).IsRequired();
            entity.Property(e => e.Reference1).HasMaxLength(50);
            entity.Property(e => e.Reference2).HasMaxLength(50);
            entity.Property(e => e.Reference3).HasMaxLength(50);
            entity.Property(e => e.Reference4).HasMaxLength(50);
            entity.Property(e => e.Reference5).HasMaxLength(50);
            entity.Property(e => e.CreateAt).IsRequired();
            entity.Property(e => e.UpdateAt);
        });


        modelBuilder.Entity<TransactionLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TransactionId).IsRequired();
            entity.Property(e => e.Account).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Reference1).HasMaxLength(50);
            entity.Property(e => e.Reference2).HasMaxLength(50);
            entity.Property(e => e.Reference3).HasMaxLength(50);
            entity.Property(e => e.Reference4).HasMaxLength(50);
            entity.Property(e => e.Reference5).HasMaxLength(50);
            entity.Property(e => e.CreateAt).IsRequired();
            entity.Property(e => e.UpdateAt);

            entity
                .HasOne(e => e.Transaction)
                .WithMany(e => e.TransactionLines)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

  
        modelBuilder.Entity<RuleExecutionLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RuleId).IsRequired();
            entity.Property(e => e.ReferenceId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.JsonData).IsRequired();
            entity.Property(e => e.ExecutionResult).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt);

            entity
                .HasOne(e => e.Rule)
                .WithMany()
                .HasForeignKey(e => e.RuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
