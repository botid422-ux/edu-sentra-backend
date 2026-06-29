# Copilot Instructions

## Project Guidelines
- User prefers fixing EF Core issues through entity configuration code only, and does not want migration files created or edited by Copilot.
- Scaffold controller endpoints from services and apply RBAC consistently with previous modules.

## Project Architecture and Business Rules
- The system is a multi-school tenant-aware role-based system.
- School registration must be public and require a school phone number and email.
- Verify school email via OTP.
- Keep school registration pending until SuperAdmin approval.
- Bind one phone number to one account/school with phone and password login.
- Post-login, users must select their role.