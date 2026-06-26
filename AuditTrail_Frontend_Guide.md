# Frontend Guide: Admin Audit Trail ViewModels

This guide explains how to integrate the newly created ViewModels into the frontend Razor views for the Admin Audit Trail feature.

## 1. Overview of ViewModels

The backend logic and data transfer rely on several newly created Data ViewModels. For the frontend, you will primarily interact with one composite model and one row-level model:

### A. [AuditTrailViewModel](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Models/Admin/AuditTrailViewModel.cs)
This model is designed for the **Audit Trail Page** and contains everything needed to render the full page.
- `Logs`: A list of `AuditLogItem` objects, each representing a single admin action (see below).
- `SearchQuery`: String for the search bar binding (searches admin name and description).
- `ActionFilter`: String for filtering by action type (maps to `AdminAction` enum values).
- `StartDate`: Nullable `DateTime` for date range filter (start).
- `EndDate`: Nullable `DateTime` for date range filter (end).
- `Pagination`: A `PaginationMeta` object (using `ASI.Basecode.WebApp.Models.Shared.PaginationMeta`) for rendering the pagination bar.

### B. [AuditLogItem](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.Services/ServiceModels/AdminLog/AuditLogItem.cs)
This is the display-ready row model for each audit log entry. **All fields arrive pre-resolved from the service layer** — no lookups or transformations are needed in the view.
- `Id`: The log entry ID.
- `AdminName`: The admin's full name (already resolved via JOIN — not a raw GUID).
- `Action`: The action type as a display string (e.g., `"BookCreated"`, `"LoanMarkedReturned"`).
- `Description`: A human-readable sentence describing what happened (e.g., `"Created Book 'The Great Gatsby'"`).
- `Timestamp`: When the action occurred.

---

## 2. Views Integration

### [AuditTrail.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/Admin/AuditTrail.cshtml)
**Model Declaration:**
```razor
@model ASI.Basecode.WebApp.Models.Admin.AuditTrailViewModel
```
*(Replace the existing `@* Expected Model *@` comment with the actual model declaration above.)*

**Key Elements to Develop:**
- **Search & Filter Forms:** Bind inputs to `@Model.SearchQuery`, `@Model.ActionFilter`, `@Model.StartDate`, and `@Model.EndDate`. The action filter dropdown should enumerate `AdminAction` enum values. Submit as a GET form to the `AuditTrail` action.
- **Column Header:** A sticky header row with columns: Timestamp, Admin, Action, Description.
- **Log Table/Grid:** Loop through `@Model.Logs` to display rows.
- **Shared Components:**
  - `_AuditLogRow.cshtml`: Use this partial to render individual rows for each `AuditLogItem` in `@Model.Logs`.
  - `_EmptyState.cshtml`: Display when `@Model.Logs` is null or empty.
  - `_PaginationBar.cshtml`: Render pagination by passing `@Model.Pagination`.

**Reference Pattern:** This page follows the same layout structure as [AdminBook/Index.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/AdminBook/Index.cshtml) (header → filters → column header → rows → pagination). The key difference is that this page is **read-only** — there are no create, edit, or delete actions.

---

### [_AuditLogRow.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/Shared/_AuditLogRow.cshtml)
**Model Declaration:**
```razor
@model ASI.Basecode.Services.ServiceModels.AuditLogItem
```
*(Replace the existing placeholder `<div>Audit Log Row Partial</div>` with actual row markup.)*

**Key Elements to Develop:**
- **Timestamp Column:** Display `@Model.Timestamp` formatted as date and time (e.g., date on one line, time below).
- **Admin Column:** Display `@Model.AdminName`. Consider showing an avatar initial circle like other admin views.
- **Action Column:** Display `@Model.Action` using the `_StatusBadge.cshtml` partial for consistent badge styling.
- **Description Column:** Display `@Model.Description` as plain text.

**Reference Pattern:** Follow the same row styling pattern as [AdminBook/Index.cshtml](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Views/AdminBook/Index.cshtml) rows — surface background, subtle border, hover effect, `animate-list-item` class.

---

## 3. Recommended Shared Components to Utilize

All these components are located in `Views/Shared/` and should be utilized via `<partial name="_ComponentName" model="modelData" />`:

| Component | Purpose | Recommended Model Binding |
| :--- | :--- | :--- |
| `_AuditLogRow.cshtml` | A single row in the audit trail table. | `AuditLogItem` |
| `_PaginationBar.cshtml` | Renders the pagination controls. Automatically preserves all query string params. | `@Model.Pagination` |
| `_StatusBadge.cshtml` | Renders a pill badge for the action type. | Pass `@Model.Action` as a string (e.g., `"BookCreated"`). |
| `_EmptyState.cshtml` | Displayed when the log list is empty. | Use inside loop: `if (!Model.Logs.Any()) { <partial name="_EmptyState" model='"No audit logs found."' /> }` |
