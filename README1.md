# Endpoint Verification Work

This file records the endpoint verification and Swagger documentation work completed on 2026-04-27.

## What was changed

- Added `Swagger/TestedEndpointDocumentationOperationFilter.cs`.
- Registered the operation filter in `Program.cs`.
- Registered missing audit-log services in `Program.cs` so audit-log endpoints can resolve their dependencies at runtime.
- Registered missing `TimetableService` in `Program.cs` so timetable controller endpoints can resolve their dependencies at runtime.
- The filter adds a Swagger `summary`, a short verification note in `description`, and a `200` response example.
- These annotations were added only for endpoints that were actually verified against the locally running API.

## Endpoints verified locally and documented

The following endpoints were tested with real requests against `http://localhost:5274` and now have Swagger summary and `200` example output:

1. `POST /api/v1/auth/login`
2. `POST /api/v1/auth/refresh`
3. `POST /api/v1/auth/logout`
4. `GET /api/v1/location/countries`
5. `GET /api/v1/location/countries/{countryId}/states`
6. `GET /api/v1/location/states/{stateId}/cities`
7. `GET /api/v1/classes/academic-levels`
8. `GET /api/v1/schools`
9. `GET /api/v1/schools/{schoolId}`
10. `GET /api/v1/schools/public/{schoolPublicId}`
11. `GET /api/v1/schools/{schoolId}/settings`
12. `GET /api/v1/schools/{schoolId}/validate-ownership`
13. `GET /api/v1/schools/active-school-list`
14. `GET /api/v1/teachers/qualifications-lookup`
15. `GET /api/v1/super-admin/dashboard`
16. `GET /api/v1/audit-logs`
17. `GET /api/v1/academic-years?schoolId={schoolId}`
18. `GET /api/v1/academic-years/active?schoolId={schoolId}`
19. `GET /api/v1/bell-schedules/days?academicYearId={academicYearId}`
20. `GET /api/v1/bell-schedules/days/{bellScheduleDayId}`
21. `GET /api/v1/bell-schedules/days/{bellScheduleDayId}/slots`
22. `GET /api/v1/bell-schedules/days/{bellScheduleDayId}/validate-ownership?schoolId={schoolId}`
23. `GET /api/v1/bell-schedules/slots/{bellScheduleSlotId}/validate-ownership?schoolId={schoolId}`
24. `GET /api/v1/timetables/section?schoolId={schoolId}&academicYearId={academicYearId}&sectionId={sectionId}`
25. `GET /api/v1/timetables/teacher?schoolId={schoolId}&academicYearId={academicYearId}&teacherId={teacherId}`

## Local verification details

- The application was started locally with the `http` launch profile on `http://localhost:5274`.
- A seeded superadmin account was used for authenticated checks.
- Seeded login used:
  - Phone: `9816607597`
  - Password: `SuperAdmin@123`
- Swagger JSON was checked after the change to confirm the tested endpoints now expose:
  - a custom `summary`
  - a `200` response example
- Timetable verification used live data for the active academic year, bell schedule day, bell schedule slot, and teacher.
- The section timetable route was verified with a non-empty placeholder `sectionId` and returned a valid `200` response with an empty `data` array because no matching timetable entries exist yet.

## Important constraints followed

- Untested endpoints were not modified.
- Endpoints that would require broader workflow setup, special files, unverified OTP values, or role-specific tenant data were left unchanged.
- No destructive git or database reset actions were used.

## Untested endpoints left unchanged

Many endpoints remain untouched because they were not safely testable within this run, including routes that depend on:

- multipart uploads and file ownership flows
- OTP values generated during registration flows
- school-admin, teacher, student, guardian, or tenant-linked records not safely available from the seeded superadmin alone
- create, update, delete, publish, approve, reject, and assignment workflows needing controlled fixture data

Examples of unchanged groups include:

1. school registration workflow endpoints other than passive inspection
2. student registration and student management endpoints
3. teacher creation and teacher assignment workflows
4. academic setup CRUD beyond the public academic-level route
5. attendance, exam, fee, library, notice, event, report, and file workflow endpoints

## Build and runtime notes

- The project builds successfully after the Swagger documentation change.
- `GET /api/v1/audit-logs` originally failed with `500` because `AuditLogService` was not registered in DI. That was fixed and re-verified locally.
- `GET /api/v1/timetables/section` and `GET /api/v1/timetables/teacher` originally failed with `500` because `TimetableService` was not registered in DI. That was fixed and re-verified locally.
- A package warning remains for `MailKit 4.15.1` (`NU1902`).
- Existing nullable and XML comment warnings already present in the project were not globally refactored because that was outside the tested-endpoint scope.

## Files changed in this session

1. `Program.cs`
2. `Swagger/TestedEndpointDocumentationOperationFilter.cs`
3. `README1.md`
