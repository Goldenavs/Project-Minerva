using Microsoft.EntityFrameworkCore;
using ASI.Basecode.Data.Models;
using System;

namespace ASI.Basecode.Data
{
    public class AsiBasecodeDBContext : DbContext
    {
        public AsiBasecodeDBContext(DbContextOptions<AsiBasecodeDBContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<AdminLog> AdminLogs { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasQueryFilter(b => !b.IsDeleted);
            modelBuilder.Entity<BookCopy>().HasQueryFilter(bc => !bc.IsDeleted);

            modelBuilder.Entity<Book>()
                .Property(b => b.ReplacementPrice).HasColumnType("decimal(18,2)");
            
            modelBuilder.Entity<Fine>()
                .Property(f => f.Amount).HasColumnType("decimal(18,2)");
            
            modelBuilder.Entity<SystemSettings>()
                .Property(s => s.BaseFineAmount).HasColumnType("decimal(18,2)");
            
            modelBuilder.Entity<SystemSettings>()
                .Property(s => s.DailyOverdueRate).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Student)
                .WithMany(u => u.LoanHistory)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Fine>()
                .HasOne(f => f.Student)
                .WithMany(u => u.Fines)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Fine>()
                .HasOne(f => f.Loan)
                .WithMany(l => l.Fines)
                .HasForeignKey(f => f.LoanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SystemSettings>().HasData(
                new SystemSettings
                {
                    Id = 1,
                    BaseFineAmount = 50.00m,
                    DailyOverdueRate = 10.00m,
                    MaxLoanLimit = 3,
                    UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}