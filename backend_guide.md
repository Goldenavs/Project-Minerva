# Backend Guide: Admin Member Management

This guide outlines the backend files to build and modify to support the Admin Member Management feature, specifically aligning with the view models used in the frontend.

## 1. Controllers Layer

The controller is responsible for handling HTTP requests, calling the appropriate services, mapping the returned data to the ViewModels, and returning the view.

### [AdminMemberController.cs](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.WebApp/Controllers/AdminMemberController.cs)
**Path:** `ASI.Basecode.WebApp/Controllers/AdminMemberController.cs`

**Key Endpoints to Develop:**
- **`GET: /AdminMember/Index`**:
  - Should accept search and filter parameters (`string searchQuery`, `string statusFilter`, `int page = 1`).
  - Call the service layer to get a paginated list of members.
  - Map the service data to `ASI.Basecode.WebApp.Models.AdminMember.MemberListViewModel`.
  - Return the `Index` view.
- **`GET: /AdminMember/Details/{id}`**:
  - Should accept the user ID as a parameter.
  - Call the service layer to retrieve the user's detailed profile, active loans, loan history, and fines.
  - Map the retrieved data to `ASI.Basecode.WebApp.Models.AdminMember.MemberDetailViewModel`.
  - Calculate `TotalUnpaidFines` before passing the model to the view.
  - Return the `Details` view.
- **`POST: /AdminMember/MarkReturned`** and **`POST: /AdminMember/MarkLost`**:
  - Action endpoints to update the status of a specific loan.
- **`POST: /AdminMember/ClearFines`**:
  - Action endpoint to clear/pay fines associated with a user.

---

## 2. Services Layer (Business Logic)

The services contain the core business rules and orchestrate data retrieval from repositories.

### [IUserService.cs](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.Services/Interfaces/IUserService.cs) & [UserService.cs](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.Services/Services/UserService.cs)
**Path:** `ASI.Basecode.Services/Interfaces/IUserService.cs` and `ASI.Basecode.Services/Services/UserService.cs`

*(Note: Depending on your architecture, you might also touch `ILoanService` or `IFineService` for specific actions).*

**Key Methods to Implement:**
- **`GetMembersAsync(...)`**: 
  - Retrieves a list of users, including their active loan counts and unpaid fines to satisfy the `MemberSummaryItem` requirements for the index page. Should support pagination, searching, and filtering.
- **`GetMemberDetailsAsync(string userId)`**:
  - Fetches a single user and their related entities (Loans, Fines). 
- **`ClearUserFinesAsync(string userId)`**:
  - Logic to mark all unpaid fines as paid for a given user.

---

## 3. Data Access Layer (Repositories)

The repositories are responsible for database interactions using Entity Framework Core. You need to ensure related data is eagerly or explicitly loaded so the service layer has all the info it needs.

### [IUserRepository.cs](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.Data/Interfaces/IUserRepository.cs) & [UserRepository.cs](file:///c:/projects/ojt_shiz/asi-basecode/ASI.Basecode.Data/Repositories/UserRepository.cs)
**Path:** `ASI.Basecode.Data/Interfaces/IUserRepository.cs` and `ASI.Basecode.Data/Repositories/UserRepository.cs`

**Key Methods to Implement/Modify:**
- **Retrieve Users with Relationships**: 
  - When fetching the user list or user details, ensure you are using `.Include(u => u.Loans)` and `.Include(u => u.Fines)` where necessary.
  - *Example:* To calculate the total unpaid fines efficiently, you might need a query that groups and sums fine amounts at the database level rather than loading all fines into memory.
- **Update Loan and Fine Status**:
  - Repositories handling Loans and Fines will need methods like `UpdateLoanStatus(int loanId, LoanStatus status)` and `UpdateFineStatus(int fineId, FineStatus status)`.

---

## 4. Mapping & AutoMapper (Optional but Recommended)

If your project utilizes AutoMapper, you should configure mappings between your Data Entities and your ViewModels to avoid manual property assignment in the controller.

**Profiles to Update:**
- Create or update mapping profiles in the WebApp or Services layer to map:
  - `User` entity -> `MemberSummaryItem`
  - `User` entity -> `UserViewModel`
  - `Loan` entity -> `LoanViewModel`
  - `Fine` entity -> `FineViewModel`

## Summary Checklist for Admin Member Management

- [ ] Create/Update `AdminMemberController` with `Index` and `Details` actions.
- [ ] Add POST actions in the controller for member-related operations (Mark Lost, Clear Fines).
- [ ] Update `IUserService` and `UserService` with business logic to aggregate Member, Loan, and Fine data.
- [ ] Ensure `UserRepository` correctly `.Include()`s related Loans and Fines to prevent N+1 query issues.
- [ ] Ensure mapping logic is implemented between Db Entities and the newly created ViewModels.
