using ASI.Basecode.Data;
using ASI.Basecode.Data.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ASI.Basecode.WebApp.Data
{
    public static class DataSeeder
    {
        public static void SeedData(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            if (!configuration.GetValue<bool>("AppSettings:SeedSampleData")) return;

            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AsiBasecodeDBContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

            logger.LogInformation("Starting database seeding from CSV files...");

            try
            {
                var basePath = Path.Combine(Directory.GetCurrentDirectory(), "SeedData");
                var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    HeaderValidated = null,
                    MissingFieldFound = null,
                    IgnoreReferences = true
                };

                // 1. Users
                if (!context.Users.Any(u => u.Role == 0) && File.Exists(Path.Combine(basePath, "users.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "users.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    var users = csv.GetRecords<User>().ToList();
                    context.Users.AddRange(users);
                    context.SaveChanges();
                    logger.LogInformation($"Seeded {users.Count} users.");
                }

                var bookMap = new Dictionary<int, int>(); // OldId -> NewId

                // 2. Books
                if (!context.Books.Any() && File.Exists(Path.Combine(basePath, "books.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "books.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    var books = csv.GetRecords<Book>().ToList();
                    
                    foreach (var book in books)
                    {
                        if (book.GenreId == 3) book.GenreId = 1;

                        var sql = @"
                            SET IDENTITY_INSERT [dbo].[Books] ON;
                            INSERT INTO [dbo].[Books] (Id, GenreId, Title, Author, ISBN, Edition, Publisher, PublicationYear, Description, CoverImageURL, ReplacementPrice, IsDeleted, CreatedAt, UpdatedAt)
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13});
                            SET IDENTITY_INSERT [dbo].[Books] OFF;";
                            
                        context.Database.ExecuteSqlRaw(sql, 
                            book.Id, book.GenreId, book.Title, book.Author, book.ISBN, book.Edition, book.Publisher, book.PublicationYear, book.Description, book.CoverImageURL, book.ReplacementPrice, book.IsDeleted, book.CreatedAt, book.UpdatedAt);
                        
                        bookMap[book.Id] = book.Id;
                    }
                    logger.LogInformation($"Seeded {books.Count} books.");
                }

                // 3. BookCopies
                if (!context.BookCopies.Any() && File.Exists(Path.Combine(basePath, "bookcopies.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "bookcopies.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    var copies = csv.GetRecords<BookCopy>().ToList();
                    
                    foreach(var copy in copies)
                    {
                        if (bookMap.TryGetValue(copy.BookId, out int newBookId))
                        {
                            copy.BookId = newBookId;
                        }
                    }

                    context.BookCopies.AddRange(copies);
                    context.SaveChanges();
                    logger.LogInformation($"Seeded {copies.Count} book copies.");
                }

                // 4. Loans
                if (!context.Loans.Any() && File.Exists(Path.Combine(basePath, "loans.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "loans.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    
                    var options = new CsvHelper.TypeConversion.TypeConverterOptions { NullValues = { "" } };
                    csv.Context.TypeConverterOptionsCache.AddOptions<DateTime?>(options);
                    
                    var loans = csv.GetRecords<Loan>().ToList();
                    context.Loans.AddRange(loans);
                    context.SaveChanges();
                    logger.LogInformation($"Seeded {loans.Count} loans.");
                }

                // 5. Fines
                if (!context.Fines.Any() && File.Exists(Path.Combine(basePath, "fines.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "fines.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    var fines = csv.GetRecords<Fine>().ToList();
                    context.Fines.AddRange(fines);
                    context.SaveChanges();
                    logger.LogInformation($"Seeded {fines.Count} fines.");
                }

                // 6. Reviews
                if (!context.Reviews.Any() && File.Exists(Path.Combine(basePath, "reviews.csv")))
                {
                    using var reader = new StreamReader(Path.Combine(basePath, "reviews.csv"));
                    using var csv = new CsvReader(reader, csvConfig);
                    var reviews = csv.GetRecords<Review>().ToList();
                    
                    foreach(var review in reviews)
                    {
                        if (bookMap.TryGetValue(review.BookId, out int newBookId))
                        {
                            review.BookId = newBookId;
                        }
                    }

                    context.Reviews.AddRange(reviews);
                    context.SaveChanges();
                    logger.LogInformation($"Seeded {reviews.Count} reviews.");
                }

                logger.LogInformation("Database CSV seeding completed successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database from CSV.");
            }
        }
    }
}
