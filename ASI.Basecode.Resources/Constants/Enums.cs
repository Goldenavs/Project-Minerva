namespace ASI.Basecode.Resources.Constants
{
    /// <summary>
    /// Class for enumerated values
    /// </summary>
    public class Enums
    {
        //Minerva Enums
        public enum UserRole      { Member = 0, Admin = 1 }
        public enum BookStatus    { Available = 0, Unavailable = 1, Discontinued = 2 }
        public enum LoanStatus    { Active = 0, Returned = 1, Overdue = 2, Lost = 3 }
        public enum FineStatus    { Unpaid = 0, Paid = 1, Waived = 2 }
        public enum FineType      { LateReturn = 0, LostBook = 1 }
        public enum ReminderStatus { None = 0, DueSoon = 1, Overdue = 2 }
        /// <summary>
        /// API Result Status
        /// </summary>
        public enum Status
        {
            Success,
            Error,
            CustomErr,
        }

        /// <summary>
        /// Login Result
        /// </summary>
        public enum LoginResult
        {
            Success = 0,
            Failed = 1,
            LockedOut = 2
        }
    }
}
