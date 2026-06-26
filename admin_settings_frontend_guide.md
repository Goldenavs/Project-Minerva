# Frontend Guide: Admin Settings

This guide explains how to integrate the newly created ViewModels into the frontend Razor views for the Admin Settings feature.

## 1. Overview of ViewModels

The frontend for the Admin Settings page relies on composite models located in `ASI.Basecode.WebApp/Models/Admin/`, alongside data transfer objects from the `ASI.Basecode.Services/ServiceModels/` namespace.

### A. [AdminSettingsViewModel](ASI.Basecode.WebApp/Models/Admin/AdminSettingsViewModel.cs)
This model is the primary composite view model designed for the **Settings Page** (`Settings.cshtml`).
- `SystemSettings`: A `SystemSettingsViewModel` containing global system parameters (e.g., `BaseFineAmount`, `MaxLoanLimit`).
- `Genres`: A list of `GenreViewModel` objects representing the existing genres in the system to be displayed in a table or list.

### B. [GenreFormViewModel](ASI.Basecode.WebApp/Models/Admin/GenreFormViewModel.cs)
This model is designed specifically for the **Add/Edit Genre Form** (typically rendered within a modal on the Settings page).
- `Id`: A nullable integer (`int?`). If `null`, the form is creating a new genre. If populated, it is editing an existing genre.
- `Name`: String for the genre's name, equipped with `[Required]` validation.
- `Description`: String for the genre's description, equipped with `[StringLength]` validation.

---

## 2. Views Integration

### [Settings.cshtml](ASI.Basecode.WebApp/Views/Admin/Settings.cshtml) (Admin Settings Page)
**Model Declaration:**
```razor
@model ASI.Basecode.WebApp.Models.Admin.AdminSettingsViewModel
```

**Key Elements to Develop:**
- **System Settings Form:** A form that binds to `@Model.SystemSettings`. You will create input fields for properties like `@Model.SystemSettings.BaseFineAmount`, `@Model.SystemSettings.MaxLoanLimit`, etc.
- **Genres Management Section:** 
  - A table or grid that loops through `@Model.Genres` to display existing genres.
  - An "Add Genre" button that triggers a modal containing a form bound to `GenreFormViewModel`.
  - "Edit" buttons on each genre row that populate and trigger the same modal.
- **Shared Components:**
  - `_GenreRow.cshtml`: Use this partial to render individual rows inside your genres table.
  - `_SettingField.cshtml`: Use this partial to render standardized input fields for the system settings form.

---

## 3. Recommended Shared Components to Utilize

All these components should be located in `Views/Shared/` and utilized via `<partial name="_ComponentName" model="modelData" />`:

| Component | Purpose | Recommended Model Binding |
| :--- | :--- | :--- |
| `_PageHeader.cshtml` | Standardized page title and breadcrumbs. | Pass a string or dynamic object with title text (e.g., "System Settings"). |
| `_SettingField.cshtml` | Reusable form field for settings. | Pass the specific setting property, input type, and label text. |
| `_GenreRow.cshtml` | A single row in the genres list. | `GenreViewModel` |
| `_ConfirmModal.cshtml` | Reusable modal for destructive actions. | Use for "Delete Genre" action confirmations. |
| `_EmptyState.cshtml` | Displayed when a list is empty. | Use inside loops: `if (!Model.Genres.Any()) { <partial name="_EmptyState" /> }` |
