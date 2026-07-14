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
            BookCreated = 0, BookUpdated = 1, BookDeleted = 2,
            BookStatusChanged = 3, BulkBooksImported = 4, CatalogExported = 5,
            CopiesAdded = 6,

            // Loan Management
            LoanMarkedReturned = 10, LoanMarkedLost = 11,

            // Member Management
            MemberFinesCleared = 20,

            // Settings
            SystemSettingsUpdated = 30,
            GenreCreated = 31, GenreUpdated = 32, GenreDeleted = 33,
            ProfileUpdated = 34,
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
