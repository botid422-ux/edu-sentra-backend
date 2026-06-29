# School Management API – Endpoint Mechanism Guide

## Legend
- 📨 **Input**: Data accepted by endpoint
- ⚙️ **Process**: Core business logic
- 🗄️ **DB**: Read/write impact
- 🔐 **Access**: Who can use endpoint

---

## Auth
- `POST /api/v1/auth/login` — 📨 phone/email + password; ⚙️ validate credentials, build provisional auth context; 🗄️ read user + roles, write login/session metadata; 🔐 Public.
- `POST /api/v1/auth/select-role` — 📨 selected role + login context; ⚙️ verify user-role mapping, mint final JWT/refresh; 🗄️ read role links, write refresh/session records; 🔐 Public (post-login flow).
- `POST /api/v1/auth/refresh` — 📨 refresh token; ⚙️ validate token rotation and issue new tokens; 🗄️ read+update refresh token store; 🔐 Public (token holder).
- `POST /api/v1/auth/logout` — 📨 refresh/session token; ⚙️ revoke active token/session; 🗄️ update/revoke refresh/session rows; 🔐 Authenticated.
- `POST /api/v1/auth/forgot-password-request` — 📨 phone/email; ⚙️ create OTP/reset challenge; 🗄️ write password-reset request + OTP; 🔐 Public.
- `POST /api/v1/auth/verify-forgot-password-request` — 📨 challenge id + OTP; ⚙️ verify OTP and unlock reset window; 🗄️ update reset-request verification status; 🔐 Public.
- `PATCH /api/v1/auth/reset-password` — 📨 new password + verified challenge token; ⚙️ hash password and invalidate old sessions; 🗄️ update user password + revoke tokens; 🔐 Public (verified requester).

## Files
- `POST /api/v1/file/upload` — 📨 multipart file + metadata; ⚙️ validate type/size, store blob; 🗄️ write file metadata (and storage pointer); 🔐 Authenticated role by feature context.
- `GET /api/v1/file/{fileId}` — 📨 fileId; ⚙️ fetch metadata; 🗄️ read file metadata; 🔐 Authenticated with ownership/tenant check.
- `DELETE /api/v1/file/{fileId}` — 📨 fileId; ⚙️ soft/hard delete file; 🗄️ update/delete file metadata (+ storage object); 🔐 Uploader/admin/authorized owner.
- `GET /api/v1/file/{fileId}/download` — 📨 fileId; ⚙️ authorize + stream file; 🗄️ read file metadata + audit access; 🔐 Authorized tenant user.
- `GET /api/v1/file/school/{schoolId}` — 📨 schoolId + paging/filter; ⚙️ list school files; 🗄️ read file metadata by school; 🔐 School-scoped readers/managers.

## Location
- `GET /api/v1/location/countries` — 📨 optional query; ⚙️ list countries; 🗄️ read master location tables; 🔐 Public/Auth (lookup).
- `GET /api/v1/location/countries/{countryId}/states` — 📨 countryId; ⚙️ list states by country; 🗄️ read location tables; 🔐 Public/Auth.
- `GET /api/v1/location/states/{stateId}/cities` — 📨 stateId; ⚙️ list cities; 🗄️ read location tables; 🔐 Public/Auth.

## Registration
- `POST /api/v1/registration/public/student` — 📨 student profile + school reference + guardian/contact; ⚙️ create student application/registration pipeline; 🗄️ write student app + linked user candidates; 🔐 Public.
- `POST /api/v1/registration/school-admin/student` — 📨 student details by school admin; ⚙️ direct school-scoped registration; 🗄️ write student + enrollment baseline; 🔐 `schooladmin`/authorized manager.
- `POST /api/v1/school-registration/start` — 📨 school basic info (must include phone+email); ⚙️ create pending school and send OTP; 🗄️ write school registration + OTP request; 🔐 Public.
- `POST /api/v1/school-registration/verify-email` — 📨 school registration id + OTP; ⚙️ verify school email; 🗄️ update verification status; 🔐 Public.
- `POST /api/v1/school-registration/resend-otp` — 📨 registration id/email; ⚙️ regenerate/reissue OTP; 🗄️ write new OTP log; 🔐 Public.
- `GET /api/v1/school-registration/{schoolId}/status` — 📨 schoolId; ⚙️ check pending/approved/rejected state; 🗄️ read school approval status; 🔐 Public requester + admins.

## SuperAdmin
- `GET /api/v1/super-admin/dashboard` — 📨 optional range/filter; ⚙️ aggregate platform metrics; 🗄️ read cross-tenant analytics tables/views; 🔐 `superadmin`.
- `POST /api/v1/super-admin/approve/school` — 📨 school approval decision + notes; ⚙️ approve/reject onboarding and activate school account; 🗄️ update school status + audit; 🔐 `superadmin`.

## School
- `GET /api/v1/schools` — 📨 pagination/filter; ⚙️ tenant catalog listing; 🗄️ read schools; 🔐 `superadmin`.
- `GET /api/v1/schools/{schoolId}` — 📨 schoolId; ⚙️ fetch details; 🗄️ read school profile; 🔐 school readers (`superadmin`,`schooladmin`,`headteacher`) with ownership checks.
- `GET /api/v1/schools/public/{schoolPublicId}` — 📨 publicId; ⚙️ fetch public-facing profile; 🗄️ read public school fields; 🔐 Public.
- `PUT /api/v1/schools/{schoolId}/profile` — 📨 profile payload; ⚙️ validate + update school identity details; 🗄️ update school profile; 🔐 school managers.
- `GET /api/v1/schools/{schoolId}/settings` — 📨 schoolId; ⚙️ load configurable settings; 🗄️ read settings row(s); 🔐 school readers.
- `PUT /api/v1/schools/{schoolId}/settings` — 📨 settings payload; ⚙️ update operational/config settings; 🗄️ update settings row(s); 🔐 school managers.
- `GET /api/v1/schools/{schoolId}/validate-ownership` — 📨 schoolId; ⚙️ verify tenant ownership against token context; 🗄️ read school-user linkage; 🔐 school readers.
- `GET /api/v1/schools/active-school-list` — 📨 search/filter; ⚙️ list active schools for admission flows; 🗄️ read active schools; 🔐 Public.

## SchoolAdmin
- `GET /api/v1/school/dashboard` — 📨 optional range/filter; ⚙️ aggregate school KPIs; 🗄️ read school-scoped metrics; 🔐 `schooladmin` (and permitted staff roles).

## AcademicYear
- `GET /api/v1/academic-years` — 📨 paging/filter; ⚙️ list years; 🗄️ read academic year table; 🔐 school readers.
- `POST /api/v1/academic-years` — 📨 year name, start/end dates; ⚙️ validate overlap rules and create; 🗄️ insert academic year; 🔐 school managers.
- `GET /api/v1/academic-years/{academicYearId}` — 📨 id; ⚙️ fetch details; 🗄️ read academic year; 🔐 school readers.
- `PUT /api/v1/academic-years/{academicYearId}` — 📨 update payload; ⚙️ apply edits if mutable; 🗄️ update academic year; 🔐 school managers.
- `POST /api/v1/academic-years/{academicYearId}/publish` — 📨 id; ⚙️ publish year for operational use; 🗄️ update lifecycle status; 🔐 school managers.
- `POST /api/v1/academic-years/{academicYearId}/close` — 📨 id; ⚙️ close year to lock transactions; 🗄️ update lifecycle status; 🔐 school managers.
- `POST /api/v1/academic-years/copy-from-previous` — 📨 source/target year options; ⚙️ clone baseline setups; 🗄️ insert copied setup records; 🔐 school managers.
- `GET /api/v1/academic-years/active` — 📨 none; ⚙️ return current active year; 🗄️ read active flag; 🔐 school readers.
- `GET /api/v1/academic-years/{academicYearId}/validate-ownership` — 📨 id; ⚙️ tenant validation; 🗄️ read school linkage; 🔐 school readers.

## Class
- `GET /api/v1/classes` — 📨 filter/paging; ⚙️ list classes; 🗄️ read classes; 🔐 school readers.
- `POST /api/v1/classes` — 📨 class name/code; ⚙️ validate uniqueness and create; 🗄️ insert class; 🔐 school managers.
- `GET /api/v1/classes/{classId}` — 📨 id; ⚙️ fetch class detail; 🗄️ read class; 🔐 school readers.
- `PUT /api/v1/classes/{classId}` — 📨 update payload; ⚙️ validate and modify; 🗄️ update class; 🔐 school managers.
- `DELETE /api/v1/classes/{classId}` — 📨 id; ⚙️ remove/deactivate class; 🗄️ soft delete/update class status; 🔐 school managers.
- `GET /api/v1/classes/lookup` — 📨 search term; ⚙️ lightweight class list for dropdowns; 🗄️ read class lookup fields; 🔐 school users.
- `GET /api/v1/classes/{classId}/validate-ownership` — 📨 id; ⚙️ tenant ownership check; 🗄️ read class-school mapping; 🔐 school readers.

## Section
- `GET /api/v1/sections` — 📨 filter/paging; ⚙️ list sections; 🗄️ read sections; 🔐 school readers.
- `POST /api/v1/sections` — 📨 section details + class link; ⚙️ create section; 🗄️ insert section; 🔐 school managers.
- `GET /api/v1/sections/{sectionId}` — 📨 id; ⚙️ fetch detail; 🗄️ read section; 🔐 school readers.
- `PUT /api/v1/sections/{sectionId}` — 📨 update payload; ⚙️ modify section metadata; 🗄️ update section; 🔐 school managers.
- `DELETE /api/v1/sections/{sectionId}` — 📨 id; ⚙️ deactivate/remove section; 🗄️ update section status; 🔐 school managers.
- `POST /api/v1/sections/{sectionId}/assign-class-teacher` — 📨 teacherId; ⚙️ map class teacher to section; 🗄️ insert/update assignment; 🔐 school managers.
- `POST /api/v1/sections/{sectionId}/remove-class-teacher` — 📨 teacher assignment ref; ⚙️ unassign teacher; 🗄️ update/delete assignment row; 🔐 school managers.
- `GET /api/v1/sections/lookup` — 📨 optional class filter; ⚙️ section dropdown list; 🗄️ read section lookup; 🔐 school users.
- `GET /api/v1/sections/{sectionId}/validate-ownership` — 📨 id; ⚙️ tenant check; 🗄️ read section-school map; 🔐 school readers.

## Subject
- `GET /api/v1/subjects` — 📨 filter/paging; ⚙️ list subjects; 🗄️ read subjects; 🔐 school readers.
- `POST /api/v1/subjects` — 📨 subject code/name; ⚙️ validate and create; 🗄️ insert subject; 🔐 school managers.
- `GET /api/v1/subjects/{subjectId}` — 📨 id; ⚙️ fetch detail; 🗄️ read subject; 🔐 school readers.
- `PUT /api/v1/subjects/{subjectId}` — 📨 update payload; ⚙️ modify subject; 🗄️ update subject; 🔐 school managers.
- `DELETE /api/v1/subjects/{subjectId}` — 📨 id; ⚙️ deactivate/remove; 🗄️ update subject status; 🔐 school managers.
- `POST /api/v1/subjects/{subjectId}/assign-teacher` — 📨 teacherId + context; ⚙️ create teacher-subject mapping; 🗄️ insert assignment row; 🔐 school managers.
- `POST /api/v1/subjects/{subjectId}/remove-teacher-assignment` — 📨 assignment ref; ⚙️ unassign teacher; 🗄️ delete/deactivate assignment; 🔐 school managers.
- `GET /api/v1/subjects/lookup` — 📨 search filter; ⚙️ lightweight list; 🗄️ read subject lookup fields; 🔐 school users.
- `GET /api/v1/subjects/{subjectId}/validate-ownership` — 📨 id; ⚙️ tenant validation; 🗄️ read ownership mapping; 🔐 school readers.

## Holiday
- `GET /api/v1/holidays` — 📨 date range/filter; ⚙️ list holidays; 🗄️ read holiday table; 🔐 school readers.
- `POST /api/v1/holidays` — 📨 holiday date/title/type; ⚙️ validate calendar conflicts and create; 🗄️ insert holiday; 🔐 school managers.
- `GET /api/v1/holidays/{holidayId}` — 📨 id; ⚙️ fetch holiday; 🗄️ read holiday; 🔐 school readers.
- `PUT /api/v1/holidays/{holidayId}` — 📨 update payload; ⚙️ modify holiday; 🗄️ update holiday; 🔐 school managers.
- `DELETE /api/v1/holidays/{holidayId}` — 📨 id; ⚙️ remove/deactivate holiday; 🗄️ update/delete holiday; 🔐 school managers.
- `GET /api/v1/holidays/is-holiday` — 📨 date + school context; ⚙️ check if date is holiday; 🗄️ read holiday calendar; 🔐 school users.
- `GET /api/v1/holidays/{holidayId}/validate-ownership` — 📨 id; ⚙️ ownership check; 🗄️ read holiday-school map; 🔐 school readers.

## GradeScale
- `GET /api/v1/grade-scales` — 📨 filter/paging; ⚙️ list grade scales; 🗄️ read grade scale tables; 🔐 school readers.
- `POST /api/v1/grade-scales` — 📨 scale definition + bands; ⚙️ validate non-overlap and create; 🗄️ insert scale + bands; 🔐 school managers.
- `GET /api/v1/grade-scales/{gradeScaleId}` — 📨 id; ⚙️ fetch detail; 🗄️ read scale + bands; 🔐 school readers.
- `PUT /api/v1/grade-scales/{gradeScaleId}` — 📨 update payload; ⚙️ update if not locked; 🗄️ update scale/bands; 🔐 school managers.
- `POST /api/v1/grade-scales/{gradeScaleId}/activate` — 📨 id; ⚙️ mark active scale; 🗄️ update active flags; 🔐 school managers.
- `POST /api/v1/grade-scales/{gradeScaleId}/lock` — 📨 id; ⚙️ lock from edits; 🗄️ update lock status; 🔐 school managers.
- `GET /api/v1/grade-scales/active` — 📨 none; ⚙️ return current active scale; 🗄️ read active scale; 🔐 school readers.
- `GET /api/v1/grade-scales/{gradeScaleId}/validate-ownership` — 📨 id; ⚙️ tenant check; 🗄️ read school linkage; 🔐 school readers.

## Teacher
- `GET /api/v1/teachers/school` — 📨 filter/paging; ⚙️ list school teachers; 🗄️ read teacher profiles; 🔐 school readers/managers.
- `GET /api/v1/teachers/{teacherId}` — 📨 id; ⚙️ fetch profile; 🗄️ read teacher; 🔐 school readers + self.
- `DELETE /api/v1/teachers/{teacherId}` — 📨 id; ⚙️ deactivate teacher account; 🗄️ update status/soft delete; 🔐 school managers.
- `GET /api/v1/teachers/me` — 📨 token context; ⚙️ return own profile; 🗄️ read current teacher record; 🔐 `teacher`.
- `POST /api/v1/teachers` — 📨 teacher profile + credentials/role mapping; ⚙️ create teacher user; 🗄️ insert user + teacher entity + role link; 🔐 school managers.
- `PUT /api/v1/teachers/{teacherId}/status` — 📨 status action; ⚙️ activate/suspend state transition; 🗄️ update teacher/user status; 🔐 school managers.
- `GET /api/v1/teachers/{teacherId}/validate-ownership` — 📨 id; ⚙️ ownership validation; 🗄️ read teacher-school mapping; 🔐 school readers.

## TeacherApplication
- `POST /api/v1/teacher-applications` — 📨 applicant details + documents; ⚙️ submit hiring application; 🗄️ insert teacher application; 🔐 Public or authenticated applicant.
- `GET /api/v1/teacher-applications/school` — 📨 filter/paging; ⚙️ list school applications; 🗄️ read teacher applications by school; 🔐 school managers.
- `GET /api/v1/teacher-applications/me` — 📨 token context; ⚙️ fetch own applications; 🗄️ read applicant-linked applications; 🔐 applicant/teacher user.
- `POST /api/v1/teacher-applications/{teacherApplicationId}/approve` — 📨 decision payload; ⚙️ approve and onboard teacher; 🗄️ update application + create teacher account/role; 🔐 school managers.
- `POST /api/v1/teacher-applications/{teacherApplicationId}/reject` — 📨 rejection reason; ⚙️ reject application; 🗄️ update application status; 🔐 school managers.
- `GET /api/v1/teacher-applications/{teacherApplicationId}/validate-ownership` — 📨 id; ⚙️ tenant check; 🗄️ read application-school map; 🔐 school readers/managers.

## TeacherRole
- `GET /api/v1/teacher-roles` — 📨 optional filter; ⚙️ list teacher role capabilities; 🗄️ read role config; 🔐 school managers/authorized staff.
- `PUT /api/v1/teacher-roles` — 📨 teacher role assignment payload; ⚙️ update role grants; 🗄️ update teacher-role mapping; 🔐 school managers.

## TeacherAssignment
- `POST /api/v1/teacher-assignments/class` — 📨 teacherId + class/section refs; ⚙️ assign class teacher; 🗄️ insert class-assignment row; 🔐 school managers.
- `GET /api/v1/teacher-assignments/class` — 📨 filter query; ⚙️ list class assignments; 🗄️ read class-assignment rows; 🔐 school readers/managers.
- `DELETE /api/v1/teacher-assignments/class/{classTeacherAssignmentId}` — 📨 assignmentId; ⚙️ unassign class teacher; 🗄️ delete/deactivate assignment; 🔐 school managers.
- `POST /api/v1/teacher-assignments/subject` — 📨 teacherId + subject/section refs; ⚙️ assign subject teacher; 🗄️ insert subject-assignment row; 🔐 school managers.
- `GET /api/v1/teacher-assignments/subject` — 📨 filter query; ⚙️ list subject assignments; 🗄️ read subject-assignment rows; 🔐 school readers/managers.
- `DELETE /api/v1/teacher-assignments/subject/{teacherSubjectAssignmentId}` — 📨 assignmentId; ⚙️ remove assignment; 🗄️ delete/deactivate mapping; 🔐 school managers.
- `GET /api/v1/teacher-assignments/class/{classTeacherAssignmentId}/validate-ownership` — 📨 id; ⚙️ tenant validation; 🗄️ read ownership map; 🔐 school readers.
- `GET /api/v1/teacher-assignments/subject/{teacherSubjectAssignmentId}/validate-ownership` — 📨 id; ⚙️ tenant validation; 🗄️ read ownership map; 🔐 school readers.

---
_This is Part 1 to keep the README clean and accurate. I can now append **Part 2** in the same style starting from `Student` through `Report` in exact order._
