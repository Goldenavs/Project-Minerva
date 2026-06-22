# Finalized ViewModels and Views Structure

This document details the final, complete structure of ViewModels and Views for Project Minerva, incorporating all feedback and resolving all gaps to cover the 43 functions in the updated Function List.

---

## 1. Enums

These enums are required to support the ViewModels and business logic. They should be placed in `ASI.Basecode.Resources/Constants/Enums.cs`.

```csharp
public enum BookStatus { Available = 0, Unavailable = 1, Discontinued = 2 }
public enum BookAvailabilityStatus { Available = 0, AllBorrowed = 1, Discontinued = 2 }
public enum LoanStatus { Active = 0, Returned = 1, Overdue = 2, Lost = 3 }
public enum ReminderStatus { None = 0, DueSoon = 1, Overdue = 2 }
public enum FineType { Overdue = 0, LostBook = 1, Damage = 2 }
public enum FineStatus { Unpaid = 0, Paid = 1 }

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
}
```

*(Note: `UserRole` { Member = 0, Admin = 1 } already exists in the project.)*

---

## 2. ServiceModels (`Services/ServiceModels/`)

These are flat Data Transfer Objects (DTOs) that map closely to database entities or provide aggregated data for service layer operations. They do not contain any UI-specific properties (like SelectLists or ActiveTabs).

### Data ViewModels

```csharp
public class UserViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public Enums.UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime CreatedTime { get; set; }
}

public class BookViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Description { get; set; }
    public string ISBN { get; set; }
    public string Publisher { get; set; }
    public DateTime PublishedDate { get; set; }
    public string CoverImageURL { get; set; }
    public int GenreId { get; set; }
}

public class BookCopyViewModel
{
    public Guid Id { get; set; }
    public int BookId { get; set; }
    public string AccessionNumber { get; set; }
    public Enums.BookStatus Status { get; set; }
    public string ConditionRemarks { get; set; }
}

public class LoanViewModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BookCopyId { get; set; }
    public string BookTitle { get; set; }       // Resolved via JOIN
    public string BookAuthor { get; set; }      // Resolved via JOIN
    public string AccessionNumber { get; set; } // Resolved via JOIN
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int RenewalCount { get; set; }
    public Enums.LoanStatus Status { get; set; }
    public Enums.ReminderStatus ReminderStatus { get; set; }
}

public class FineViewModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid LoanId { get; set; }
    public string BookTitle { get; set; }       // Resolved via JOIN
    public decimal Amount { get; set; }
    public Enums.FineType FineType { get; set; }
    public Enums.FineStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}

public class ReviewViewModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int BookId { get; set; }
    public string ReviewerName { get; set; }    // Resolved via JOIN
    public int Rating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GenreViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}

public class AdminLogViewModel
{
    public long Id { get; set; }
    public Guid AdminId { get; set; }
    public Enums.AdminAction Action { get; set; }
    public string TargetEntity { get; set; }
    public string TargetID { get; set; }
    public DateTime Timestamp { get; set; }
}

public class SystemSettingsViewModel
{
    public int Id { get; set; }
    public decimal BaseFineAmount { get; set; }
    public decimal DailyOverdueRate { get; set; }
    public int MaxLoanLimit { get; set; }
    public int StandardLoanDays { get; set; }
    public int MaxRenewals { get; set; }
}
```

### Shared UI Component Models

These are used inside ViewComponents or partial views across different pages.

```csharp
public class PaginationMeta
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public int ItemsPerPage { get; set; }
}

public class BookSummaryItem
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public string ISBN { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}

public class BookCardItem
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string CoverImageURL { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public double AverageRating { get; set; }
}

public class MemberSummaryItem
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int ActiveLoansCount { get; set; }
    public decimal TotalUnpaidFines { get; set; }
    public bool IsActive { get; set; }
    public bool IsEmailVerified { get; set; }
}

public class RecentTitleItem
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public DateTime AddedDate { get; set; }
}

public class TopBorrowedBook
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public int BorrowCount { get; set; }
}

public class BorrowingTrendPoint
{
    public DateTime Date { get; set; }
    public int BorrowCount { get; set; }
}

public class RecentActivityItem
{
    public string Description { get; set; }
    public DateTime Timestamp { get; set; }
    public string IconClass { get; set; }
}

public class AuditLogItem
{
    public long Id { get; set; }
    public string AdminName { get; set; }     // Resolved via JOIN
    public string Action { get; set; }        // Enum name as string
    public string Description { get; set; }   // Computed from Action + Targets
    public DateTime Timestamp { get; set; }
}

public class RecentReportItem
{
    public string ReportName { get; set; }
    public DateTime GeneratedAt { get; set; }
    public string GeneratedBy { get; set; }
    public string DownloadLink { get; set; }
}
```

---

## 3. WebApp Models (`WebApp/Models/`)

These are composite view models. Each is strongly typed to a specific Razor View and may contain UI-specific properties (like layout states or dropdown lists).

### Authentication & Account (`Account/`)

```csharp
public class LoginViewModel
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool RememberMe { get; set; }
}

public class SignupViewModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}

public class ForgotPasswordViewModel
{
    public string Email { get; set; }
    public bool EmailSent { get; set; } // Triggers success state UI
}

public class ResetPasswordViewModel
{
    public string Token { get; set; } // From email link
    public string Email { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
}

public class ChangePasswordViewModel
{
    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
}
```

### Layouts & Navigation (`Shared/`)

```csharp
public class LandingPageViewModel
{
    public List<RecentTitleItem> FeaturedBooks { get; set; }
    public int TotalBooksCount { get; set; }
    public int ActiveMembersCount { get; set; }
}

public class AdminNavViewModel
{
    public string ActiveSection { get; set; } // "Dashboard", "Books", "Members", etc.
}

public class MemberNavViewModel
{
    public string ActiveSection { get; set; } // "Catalog", "MyLoans", "Profile"
}

public class AvatarDropdownViewModel
{
    public string UserName { get; set; }
    public Enums.UserRole Role { get; set; }
}
```

### Admin Workflows (`Admin/`, `AdminBook/`, `AdminMember/`)

```csharp
public class AdminDashboardViewModel
{
    // KPIs
    public int TotalUniqueTitles { get; set; }
    public int TotalPhysicalCopies { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueItems { get; set; }
    
    // Charts & Lists
    public List<BorrowingTrendPoint> BorrowingTrend { get; set; }
    public List<RecentActivityItem> RecentActivity { get; set; }
    public List<TopBorrowedBook> TopBorrowedBooks { get; set; }
}

public class BookListViewModel
{
    public List<BookSummaryItem> Books { get; set; }
    public string SearchQuery { get; set; }
    public int? GenreFilterId { get; set; }
    public Enums.BookAvailabilityStatus? StatusFilter { get; set; }
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GenreOptions { get; set; }
    public PaginationMeta Pagination { get; set; }
}

public class AdminBookDetailViewModel
{
    public BookViewModel BookDetails { get; set; }
    public List<BookCopyViewModel> Copies { get; set; } // Replaces AddCopiesViewModel (now just a POST target)
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
}

public class EditBookViewModel
{
    public int? Id { get; set; } // Null for "Add New"
    public string Title { get; set; }
    public string Author { get; set; }
    public string Description { get; set; }
    public string ISBN { get; set; }
    public string Publisher { get; set; }
    public DateTime PublishedDate { get; set; }
    public int GenreId { get; set; }
    public string CoverImageURL { get; set; }
    public int InitialCopyCount { get; set; } // Only used when Id is null
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GenreOptions { get; set; }
}

public class MemberListViewModel
{
    public List<MemberSummaryItem> Members { get; set; }
    public string SearchQuery { get; set; }
    public string StatusFilter { get; set; } // "All", "Active", "Suspended"
    public PaginationMeta Pagination { get; set; }
}

public class MemberDetailViewModel
{
    public UserViewModel MemberInfo { get; set; }
    public List<LoanViewModel> ActiveLoans { get; set; }
    public List<LoanViewModel> LoanHistory { get; set; }
    public List<FineViewModel> Fines { get; set; }
    public decimal TotalUnpaidFines { get; set; }
}

public class AuditTrailViewModel
{
    public List<AuditLogItem> Logs { get; set; }
    public string SearchQuery { get; set; }
    public Enums.AdminAction? ActionFilter { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public PaginationMeta Pagination { get; set; }
}

public class ReportsCenterViewModel
{
    public List<RecentReportItem> RecentReports { get; set; }
    public ReportRequestModel RequestForm { get; set; }
}

public class ReportRequestModel
{
    public string ReportType { get; set; } // "Borrowing", "Inventory", "Member"
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class AdminSettingsViewModel
{
    public SystemSettingsViewModel SystemSettings { get; set; }
    public List<GenreViewModel> Genres { get; set; }
}

public class GenreFormViewModel
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}

public class AdminProfileViewModel
{
    public UserViewModel ProfileInfo { get; set; }
    public bool IsEditMode { get; set; }
    public ChangePasswordViewModel ChangePasswordForm { get; set; }
}
```

### Member Workflows (`Catalog/`, `Loan/`, `Profile/`)

```csharp
public class MemberCatalogViewModel
{
    public List<BookCardItem> Books { get; set; }
    public string SearchQuery { get; set; }
    public int? ActiveGenreId { get; set; }
    public List<GenreViewModel> Genres { get; set; }
    public PaginationMeta Pagination { get; set; }
}

public class MemberBookDetailViewModel
{
    public BookViewModel BookDetails { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
    public bool IsAvailable { get; set; }
    public List<ReviewViewModel> Reviews { get; set; }
}

public class SubmitReviewViewModel
{
    public int BookId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; }
}

public class MemberLoansViewModel
{
    public List<LoanViewModel> CurrentLoans { get; set; } // Active/Overdue
    public List<LoanViewModel> LoanHistory { get; set; }  // Returned/Lost
    public string ActiveTab { get; set; }                 // "Current" or "History"
}

public class MemberProfileViewModel
{
    public UserViewModel ProfileInfo { get; set; }
    public bool IsEditMode { get; set; }
    public ChangePasswordViewModel ChangePasswordForm { get; set; }
    public List<FineViewModel> Fines { get; set; }
    public decimal TotalUnpaidFines { get; set; }
}
```

---

## 4. Proposed Views Folder Structure

This structure uses standard ASP.NET MVC layout conventions. Sub-folders correspond exactly to Controllers.

```
Views/
├── _ViewImports.cshtml                   ← Global namespace imports
├── _ViewStart.cshtml                     ← Global layout definition
│
├── Account/                              ← AccountController
│   ├── Login.cshtml                      ← Existing login view
│   ├── Signup.cshtml                     ← Replaces Register.cshtml
│   ├── ForgotPassword.cshtml             ← Request reset link
│   ├── ResetPassword.cshtml              ← Password reset form
│   └── VerifyEmail.cshtml                ← Landing page after clicking email link
│
├── Home/                                 ← HomeController
│   └── Index.cshtml                      ← Landing Page view
│
├── Admin/                                ← AdminController
│   ├── Dashboard.cshtml                  ← Dashboard with KPIs and charts
│   ├── AuditTrail.cshtml                 ← Audit logs table
│   ├── Reports.cshtml                    ← Report generation center
│   ├── Settings.cshtml                   ← System Settings + Genres CRUD
│   └── Profile.cshtml                    ← Admin profile + password change
│
├── AdminBook/                            ← AdminBookController
│   ├── Index.cshtml                      ← Paginated book list
│   ├── Details.cshtml                    ← Details + Physical Copies Inventory table + Add Copies btn
│   └── Edit.cshtml                       ← Book form (Add new or Update existing)
│
├── AdminMember/                          ← AdminMemberController
│   ├── Index.cshtml                      ← Member list with status badges
│   └── Details.cshtml                    ← Member info, Loan history, Mark Returned/Lost btns
│
├── Catalog/                              ← CatalogController
│   ├── Index.cshtml                      ← Member book browsing with genre sidebar
│   └── Details.cshtml                    ← Member book view + Borrow Button + Reviews
│
├── Loan/                                 ← LoanController
│   └── Index.cshtml                      ← Member Loans view (Tabs: Current Loans / History)
│
├── Profile/                              ← ProfileController
│   └── Index.cshtml                      ← Member Profile view + Change Password + Fines overview
│
└── Shared/
    ├── _Layout.cshtml                    ← Existing root layout
    ├── _AdminLayout.cshtml               ← Layout for Admin views
    ├── _MemberLayout.cshtml              ← Layout for Member views
    ├── _AuthLayout.cshtml                ← Layout for Login/Signup/Password flows
    ├── _PublicLayout.cshtml              ← Layout for Landing Page
    ├── _PublicNav.cshtml                 ← Navigation bar for public views
    ├── _AdminNav.cshtml                  ← Sidebar/Nav for Admin
    ├── _MemberNav.cshtml                 ← Topnav/Sidebar for Members
    ├── _AvatarDropdown.cshtml            ← Shared user profile dropdown
    ├── _StatusBadge.cshtml               ← Reusable pill badge (e.g. Active, Overdue)
    ├── _PageHeader.cshtml                ← Reusable page title and breadcrumbs
    ├── _PaginationBar.cshtml             ← Reusable pagination controls
    ├── _EmptyState.cshtml                ← "No data found" placeholders
    ├── _ConfirmModal.cshtml              ← Reusable deletion/action confirmation modal
    ├── _BulkImportModal.cshtml           ← Modal for CSV upload
    ├── _BookCard.cshtml                  ← Member catalog book card
    ├── _BookCopyRow.cshtml               ← Admin inventory row (Accession # + Status dropdown)
    ├── _BookMetaGrid.cshtml              ← Standardized book detail display grid
    ├── _FineRow.cshtml                   Fine detail row
    ├── _FineBreakdownPanel.cshtml        ← Member profile panel showing fine summary
    ├── _SuspensionBanner.cshtml          ← Red alert banner if member has unpaid fines
    ├── _LoanRow.cshtml                   ← Admin member detail loan row (with actions)
    ├── _MemberRow.cshtml                 ← Admin member list row
    ├── _AuditLogRow.cshtml               ← Audit trail row
    ├── _GenreRow.cshtml                  ← Settings genre row
    ├── _SettingField.cshtml              ← Reusable form field for settings
    ├── Error.cshtml                      ← Standard error page
    │
    └── Components/                       ← View Components
        ├── BorrowingTrendChart/
        │   └── Default.cshtml
        ├── InventoryStatusRing/
        │   └── Default.cshtml
        ├── StatCard/
        │   └── Default.cshtml
        ├── GenreSidebar/
        │   └── Default.cshtml
        ├── RecentActivityFeed/
        │   └── Default.cshtml
        └── ReviewList/
            └── Default.cshtml
```
