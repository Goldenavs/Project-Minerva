# Frontend Guide: Admin Member Management ViewModels

This guide explains how to integrate the newly created ViewModels into the frontend Razor views for the Admin Member Management feature.

## 1. Overview of ViewModels

The backend logic and data transfer rely on several newly created Data ViewModels. For the frontend, you will primarily interact with two composite models located in `ASI.Basecode.WebApp/Models/AdminMember/`:

### A. [MemberListViewModel](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Models/AdminMember/MemberListViewModel.cs)
This model is designed for the **Member List Page** (index). 
- `Members`: A list of `MemberSummaryItem` objects containing basic info, active loan counts, and total unpaid fines.
- `SearchQuery`: String for the search bar binding.
- `StatusFilter`: String for filtering members by status.
- `Pagination`: A `PaginationMeta` object (using `ASI.Basecode.WebApp.Models.Shared.PaginationMeta`) for rendering the pagination bar.

### B. [MemberDetailViewModel](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Models/AdminMember/MemberDetailViewModel.cs)
This model is designed for the **Member Details Page** and contains comprehensive data for a single member.
- `MemberInfo`: A `UserViewModel` containing all user properties (name, email, phone, status, etc.).
- `ActiveLoans`: A list of `LoanViewModel` representing items currently borrowed.
- `LoanHistory`: A list of `LoanViewModel` representing past loans.
- `Fines`: A list of `FineViewModel` representing all fines associated with the user.
- `TotalUnpaidFines`: A quick decimal summary of outstanding balances.

---

## 2. Views Integration

### [Index.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/AdminMember/Index.cshtml) (Member List)
**Model Declaration:**
```razor
@model ASI.Basecode.WebApp.Models.AdminMember.MemberListViewModel
```
*(Make sure to update the commented-out `ASI.Basecode.WebApp.Models.MemberListViewModel` to include `.AdminMember.` as shown above).*

**Key Elements to Develop:**
- **Search & Filter Forms:** Bind inputs to `@Model.SearchQuery` and `@Model.StatusFilter`.
- **Member Table/Grid:** Loop through `@Model.Members` to display rows.
- **Shared Components:**
  - `_MemberRow.cshtml`: Use this partial to render individual rows for `@Model.Members`.
  - `_StatusBadge.cshtml`: Pass the member's `IsActive` state to render the appropriate badge.
  - `_PaginationBar.cshtml`: Render pagination by passing `@Model.Pagination`.

---

### [Details.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/AdminMember/Details.cshtml) (Member Details)
**Model Declaration:**
```razor
@model ASI.Basecode.WebApp.Models.AdminMember.MemberDetailViewModel
```
*(Make sure to update the commented-out `ASI.Basecode.WebApp.Models.MemberDetailViewModel` to include `.AdminMember.` as shown above).*

**Key Elements to Develop:**
- **Profile Header:** Display data from `@Model.MemberInfo` (e.g., `@Model.MemberInfo.FirstName`, `@Model.MemberInfo.Email`).
- **Status Badges:** Use `_StatusBadge.cshtml` to show the account status, and `_SuspensionBanner.cshtml` if `@Model.TotalUnpaidFines > 0`.
- **Active Loans Section:** Loop through `@Model.ActiveLoans`. Include buttons/forms here to trigger the "Mark Returned" or "Mark Lost" actions.
- **Fines Section:** Display `@Model.TotalUnpaidFines`. Loop through `@Model.Fines` to show fine details. Include a "Clear Fines" action button for unpaid fines.
- **Shared Components:**
  - `_LoanRow.cshtml`: Pass `LoanViewModel` items to render loan details.
  - `_FineRow.cshtml`: Pass `FineViewModel` items to render fine details.

---

## 3. Recommended Shared Components to Utilize

All these components are located in `Views/Shared/` and should be utilized via `<partial name="_ComponentName" model="modelData" />`:

| Component | Purpose | Recommended Model Binding |
| :--- | :--- | :--- |
| `_PageHeader.cshtml` | Standardized page title and breadcrumbs. | Pass a string or dynamic object with title text. |
| `_PaginationBar.cshtml` | Renders the pagination controls. | `@Model.Pagination` |
| `_StatusBadge.cshtml` | Renders a pill badge for statuses. | Enums like `LoanStatus`, `FineStatus`, or boolean `IsActive`. |
| `_EmptyState.cshtml` | Displayed when a list is empty. | Use inside loops: `if (!Model.Members.Any()) { <partial name="_EmptyState" /> }` |
| `_MemberRow.cshtml` | A single row in the member list. | `MemberSummaryItem` |
| `_LoanRow.cshtml` | A single row displaying a loan. | `LoanViewModel` |
| `_FineRow.cshtml` | A single row displaying a fine. | `FineViewModel` |
| `_SuspensionBanner.cshtml` | Alert shown if member owes money. | Display conditionally if `@Model.TotalUnpaidFines > 0`. |
| `_ConfirmModal.cshtml` | Reusable modal for destructive actions. | Use for "Clear Fines" or "Mark Lost" confirmations. |
