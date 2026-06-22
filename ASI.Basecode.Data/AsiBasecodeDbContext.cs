using Microsoft.EntityFrameworkCore;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Resources.Constants;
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

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Fiction", Description = "Novels, short stories, and imaginative narratives", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 2, Name = "Non-Fiction", Description = "Factual works based on real events and information", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 3, Name = "Science", Description = "Natural sciences, physics, biology, and chemistry", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 4, Name = "History", Description = "Historical accounts, world events, and civilizations", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 5, Name = "Biography", Description = "Life stories of notable individuals", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 6, Name = "Technology", Description = "Computing, engineering, and digital innovation", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) },
                new Genre { Id = 7, Name = "Classics", Description = "Timeless and enduring literary works", CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Pre-hashed passwords (BCrypt, cost 11):
            //   Admin123!   -> the hash below
            //   Student123! -> the hash below
            // Using static values to prevent EF Core model instability.
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FirstName = "System",
                    LastName = "Admin",
                    Email = "admin@admin.com",
                    PasswordHash = "$2a$11$FZrWL3nHzpkLqTh20AZlwOP0s/dqzoSMJb4QBkCcguCiLO/4.QyCm",
                    Role = Enums.UserRole.Admin,
                    IsActive = true,
                    IsEmailVerified = true,
                    FailedLoginCount = 0,
                    CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FirstName = "Regular",
                    LastName = "Member",
                    Email = "member@member.com",
                    PasswordHash = "$2a$11$pw4yJXIxNdXrp84zV3bSJe/Fe8IRIis30wMPkHNVK3y/jZSRLo4Tq",
                    Role = Enums.UserRole.Member,
                    IsActive = true,
                    IsEmailVerified = true,
                    FailedLoginCount = 0,
                    CreatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed Genres
            var now = new DateTime(2026, 6, 19, 0, 0, 0, DateTimeKind.Utc);
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Fiction", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 2, Name = "Non-Fiction", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 3, Name = "Mystery", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 4, Name = "Fantasy", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 5, Name = "Science Fiction", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 6, Name = "Biography", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 7, Name = "History", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 8, Name = "Romance", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 9, Name = "Horror", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 10, Name = "Thriller", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 11, Name = "Self-Help", CreatedAt = now, UpdatedAt = now },
                new Genre { Id = 12, Name = "Poetry", CreatedAt = now, UpdatedAt = now }
            );
        }
    }
}