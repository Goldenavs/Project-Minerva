using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    /// <summary>
    /// Sterilize the database by purging all transactional and user-generated data.
    /// Preserves: SystemSettings (reset to defaults), seed Users, seed Genres.
    /// Deletion order follows FK dependency chain (leaf tables first).
    /// </summary>
    public partial class SterilizeDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // =============================================
            // PHASE 1: Delete all transactional data (FK-safe order)
            // =============================================

            // 1. Fines (leaf — FK to Loans, Users)
            migrationBuilder.Sql("DELETE FROM [Fines];");

            // 2. Reviews (leaf — FK to Books, Users)
            migrationBuilder.Sql("DELETE FROM [Reviews];");

            // 3. AdminLogs (leaf — FK to Users)
            migrationBuilder.Sql("DELETE FROM [AdminLogs];");

            // 4. Loans (FK to BookCopies, Users)
            migrationBuilder.Sql("DELETE FROM [Loans];");

            // 5. BookCopies (FK to Books)
            migrationBuilder.Sql("DELETE FROM [BookCopies];");

            // 6. Books (FK to Genres)
            migrationBuilder.Sql("DELETE FROM [Books];");

            // =============================================
            // PHASE 2: Purge non-seed reference data
            // =============================================

            // 7. Genres — keep the 12 seeded genres (Id 1–12)
            migrationBuilder.Sql("DELETE FROM [Genres] WHERE [Id] NOT IN (1,2,3,4,5,6,7,8,9,10,11,12);");

            // 8. Users — keep the 2 seed accounts
            migrationBuilder.Sql(@"
                DELETE FROM [Users] 
                WHERE [Id] NOT IN (
                    '11111111-1111-1111-1111-111111111111',
                    '22222222-2222-2222-2222-222222222222'
                );");

            // =============================================
            // PHASE 3: Reset SystemSettings to defaults
            // =============================================

            migrationBuilder.Sql(@"
                UPDATE [SystemSettings] 
                SET [BaseFineAmount]   = 50.00,
                    [DailyOverdueRate] = 10.00,
                    [MaxLoanLimit]     = 3,
                    [StandardLoanDays] = 0,
                    [MaxRenewals]      = 0,
                    [UpdatedAt]        = GETUTCDATE()
                WHERE [Id] = 1;");

            // =============================================
            // PHASE 4: Reseed identity columns
            // =============================================

            // Books — next insert will be Id = 1
            migrationBuilder.Sql("DBCC CHECKIDENT ('[Books]', RESEED, 0);");

            // Genres — next insert will be Id = 13 (after the 12 seeds)
            migrationBuilder.Sql("DBCC CHECKIDENT ('[Genres]', RESEED, 12);");

            // AdminLogs — next insert will be Id = 1
            migrationBuilder.Sql("DBCC CHECKIDENT ('[AdminLogs]', RESEED, 0);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Data deletion is irreversible — no meaningful Down() is possible.
            // Rolling back this migration will only remove it from __EFMigrationsHistory,
            // but cannot restore the deleted data.
        }
    }
}
