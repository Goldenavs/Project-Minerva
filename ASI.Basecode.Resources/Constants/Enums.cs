using System.ComponentModel.DataAnnotations;

namespace ASI.Basecode.Resources.Constants
{
    public class Enums
    {
        //Minerva Enums
        public enum UserRole      { Member = 0, Admin = 1 }
        public enum BookStatus
        {
            Available     = 0,
            Borrowed      = 1,
            Discontinued  = 2,
            Maintenance   = 3,
            Lost          = 4
        }
        
        public enum BookAvailabilityStatus
        {
            Available    = 0,
            AllBorrowed  = 1,
            Unavailable  = 2,
            Discontinued = 3
        }

        public enum LoanStatus    { Active = 0, Returned = 1, Overdue = 2, Lost = 3 }
        public enum FineStatus    { Unpaid = 0, Paid = 1 }
        public enum FineType      { Overdue = 0, LostBook = 1, Damage = 2 }
        public enum ReminderStatus { None = 0, DueSoon = 1, Overdue = 2 }
        
        public enum AdminAction
        {
            // Book Management
            [Display(Name = "Book Created")] BookCreated = 0,
            [Display(Name = "Book Updated")] BookUpdated = 1,
            [Display(Name = "Book Deleted")] BookDeleted = 2,
            [Display(Name = "Book Status Changed")] BookStatusChanged = 3,
            [Display(Name = "Bulk Books Imported")] BulkBooksImported = 4,
            [Display(Name = "Catalog Exported")] CatalogExported = 5,
            [Display(Name = "Copies Added")] CopiesAdded = 6,

            // Loan Management
            [Display(Name = "Loan Marked Returned")] LoanMarkedReturned = 10,
            [Display(Name = "Loan Marked Lost")] LoanMarkedLost = 11,

            // Member Management
            [Display(Name = "Member Fines Cleared")] MemberFinesCleared = 20,

            // Settings
            [Display(Name = "System Settings Updated")] SystemSettingsUpdated = 30,
            [Display(Name = "Genre Created")] GenreCreated = 31,
            [Display(Name = "Genre Updated")] GenreUpdated = 32,
            [Display(Name = "Genre Deleted")] GenreDeleted = 33,
            [Display(Name = "Profile Updated")] ProfileUpdated = 34,
        }

        //API Result Status
        public enum Status
        {
            Success,
            Error,
            CustomErr,
        }

        //Login Result
        public enum LoginResult
        {
            Success = 0,
            Failed = 1,
            LockedOut = 2,
            EmailNotVerified = 3
        }
    }
}
