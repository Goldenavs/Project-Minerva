# Title (e.g., [Feature] Implement Auth ViewModels & Mailtrap)

## Description
*Briefly explain what this PR does and why it was created.*

## Related Links
- **Task Tracker:** [Project Minerva Task Tracker](https://docs.google.com/spreadsheets/d/18GmPz8wfkEnB-yKQRYQRaDH82O5V1hbTmOevTHJnQJo/edit?usp=sharing)

## Changes Made
**Backend:**
- Created `LoginViewModel`, `SignupViewModel`.
- Added `IEmailService` for Mailtrap.
- Generated new DB Migration for seed data.

**Frontend:**
- Wired up `_AuthLayout.cshtml`.
- Added form validation for Login.

## Manual UAT Instructions
*Step-by-step instructions for the reviewer on how to test the Happy Path and Edge Cases.*
1. Pull the branch and run `dotnet ef database update` (New migration included!).
2. Launch the app and navigate to `/Login`.
3. **Happy Path:** Enter `admin@minerva.local` / `Admin123!` and ensure you hit the Dashboard.
4. **Edge Case:** Enter the wrong password 5 times to trigger the brute-force lockout. 
5. Check your local Mailtrap inbox to verify the lockout email was sent.

## Type of Change
- [ ] Bug fix (non-breaking change which fixes an issue)
- [ ] New feature (non-breaking change which adds functionality)
- [ ] Refactoring (improving existing code/UI without changing core functionality)
- [ ] Breaking change (Fix or feature that requires a DB Migration or breaks existing contracts)
- [ ] Release (Preparing for a major version or milestone deployment)