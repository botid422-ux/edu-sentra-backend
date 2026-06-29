using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SchoolManagement.Swagger;

public sealed class TestedEndpointDocumentationOperationFilter : IOperationFilter
{
    private sealed record TestedEndpointDoc(string Summary, string ExampleJson);

    private static readonly IReadOnlyDictionary<string, TestedEndpointDoc> Docs =
        new Dictionary<string, TestedEndpointDoc>(StringComparer.OrdinalIgnoreCase)
        {
            ["Auth:Login"] = new(
                "Authenticate a seeded superadmin and return access and refresh tokens.",
                "{\"success\":true,\"message\":\"Login successful.\",\"data\":{\"requiresRoleSelection\":false,\"temporaryToken\":null,\"temporaryTokenExpiresInSeconds\":null,\"roles\":[{\"roleType\":\"superadmin\",\"schoolId\":null,\"schoolName\":null}],\"tokens\":{\"accessToken\":\"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.example\",\"refreshToken\":\"REFRESH_TOKEN_EXAMPLE\",\"accessTokenExpiresAt\":\"2026-04-27T08:33:44.6637722Z\",\"refreshTokenExpiresAt\":\"2026-05-04T13:18:44.6742516Z\",\"roleType\":\"superadmin\",\"schoolId\":null,\"schoolName\":null}},\"timestamp\":\"2026-04-27T13:18:44.7559991Z\"}"),
            ["Auth:RefreshToken"] = new(
                "Exchange a valid refresh token for a fresh token pair.",
                "{\"success\":true,\"message\":\"Token refreshed successfully.\",\"data\":{\"accessToken\":\"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.example\",\"refreshToken\":\"NEW_REFRESH_TOKEN_EXAMPLE\",\"accessTokenExpiresAt\":\"2026-04-27T08:34:31.9774645Z\",\"refreshTokenExpiresAt\":\"2026-05-04T13:19:31.9775537Z\",\"roleType\":\"superadmin\",\"schoolId\":null,\"schoolName\":null},\"timestamp\":\"2026-04-27T13:19:31.9795802Z\"}"),
            ["Auth:Logout"] = new(
                "Revoke the current refresh token for the authenticated session.",
                "{\"success\":true,\"message\":\"Logged out successfully.\",\"data\":null,\"timestamp\":\"2026-04-27T13:20:02.3402566Z\"}"),
            ["Location:GetCountries"] = new(
                "List the seeded countries available in reference data.",
                "[{\"id\":\"e2d58f6c-8bd7-4763-95b7-9e3a1d02b3e0\",\"name\":\"Nepal\",\"code\":\"NP\"}]"),
            ["Location:GetStatesByCountry"] = new(
                "List the seeded states for a selected country.",
                "[{\"id\":\"70c238e9-7d88-4797-af42-9745f3c307af\",\"countryId\":\"e2d58f6c-8bd7-4763-95b7-9e3a1d02b3e0\",\"name\":\"Bagmati Province\"},{\"id\":\"80a01c8e-3b39-4348-b778-5c62674833cb\",\"countryId\":\"e2d58f6c-8bd7-4763-95b7-9e3a1d02b3e0\",\"name\":\"Gandaki Province\"}]"),
            ["Location:GetCitiesByState"] = new(
                "List the seeded cities for a selected state.",
                "[{\"id\":\"f8e3afa6-bbae-496c-9896-63a2ffdeda83\",\"stateId\":\"70c238e9-7d88-4797-af42-9745f3c307af\",\"name\":\"Kathmandu\"},{\"id\":\"4712fd06-8d9c-44b4-a3d2-7c37bcde6299\",\"stateId\":\"70c238e9-7d88-4797-af42-9745f3c307af\",\"name\":\"Lalitpur\"}]"),
            ["Class:Get"] = new(
                "Return academic levels when the school exists, or an availability message when it does not.",
                "{\"success\":true,\"message\":\"Academic levels fetched successfully.\",\"data\":{\"message\":\"Available Soon\"},\"timestamp\":\"2026-04-27T13:18:49.5587996Z\"}"),
            ["School:GetSchools"] = new(
                "List schools available to the authenticated superadmin.",
                "{\"success\":true,\"message\":\"Schools fetched successfully.\",\"data\":[{\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"schoolPublicId\":\"cf3b93f3-00f5-4ae8-93e9-4cd5f7a5aabc\",\"name\":\"Shree Maheshwori Secondary School\",\"schoolCode\":\"\",\"phoneNumber\":\"9816607597\",\"email\":\"samir.baral5180@gmail.com\",\"cityName\":\"Pokhara\",\"status\":\"Active\"}],\"timestamp\":\"2026-04-27T13:19:31.9942058Z\"}"),
            ["School:GetById"] = new(
                "Get full school details for a school the current user can read.",
                "{\"success\":true,\"message\":\"School detail fetched successfully.\",\"data\":{\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"schoolPublicId\":\"cf3b93f3-00f5-4ae8-93e9-4cd5f7a5aabc\",\"schoolCode\":\"\",\"name\":\"Shree Maheshwori Secondary School\",\"address\":\"Pokhara-22, Lukunswara\",\"phoneNumber\":\"9816607597\",\"email\":\"samir.baral5180@gmail.com\",\"establishedDate\":\"2026-04-16\",\"countryId\":\"e2d58f6c-8bd7-4763-95b7-9e3a1d02b3e0\",\"stateId\":\"80a01c8e-3b39-4348-b778-5c62674833cb\",\"cityId\":\"89102de7-69a9-4ce5-a7dd-7b4f3c72d8e2\",\"academicDetails\":\"-\",\"gradeRangeFrom\":\"Nursary\",\"gradeRangeTo\":\"Class 10\",\"logoFileId\":\"ca430fe4-a413-4bab-89d9-e7e299ccd356\",\"status\":\"Active\",\"studentBorrowLimit\":1,\"teacherBorrowLimit\":1},\"timestamp\":\"2026-04-27T13:20:27.9590015Z\"}"),
            ["School:GetByPublicId"] = new(
                "Get the public profile for an active school by public identifier.",
                "{\"success\":true,\"message\":\"School detail fetched successfully.\",\"data\":{\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"schoolPublicId\":\"cf3b93f3-00f5-4ae8-93e9-4cd5f7a5aabc\",\"schoolCode\":\"\",\"name\":\"Shree Maheshwori Secondary School\",\"address\":\"Pokhara-22, Lukunswara\",\"phoneNumber\":\"9816607597\",\"email\":\"samir.baral5180@gmail.com\",\"establishedDate\":\"2026-04-16\",\"countryId\":\"e2d58f6c-8bd7-4763-95b7-9e3a1d02b3e0\",\"stateId\":\"80a01c8e-3b39-4348-b778-5c62674833cb\",\"cityId\":\"89102de7-69a9-4ce5-a7dd-7b4f3c72d8e2\",\"academicDetails\":\"-\",\"gradeRangeFrom\":\"Nursary\",\"gradeRangeTo\":\"Class 10\",\"logoFileId\":\"ca430fe4-a413-4bab-89d9-e7e299ccd356\",\"status\":\"Active\",\"studentBorrowLimit\":1,\"teacherBorrowLimit\":1},\"timestamp\":\"2026-04-27T13:20:02.2111476Z\"}"),
            ["School:GetSettings"] = new(
                "Get borrowing settings for a readable school.",
                "{\"success\":true,\"message\":\"School settings fetched successfully.\",\"data\":{\"studentBorrowLimit\":1,\"teacherBorrowLimit\":1},\"timestamp\":\"2026-04-27T13:20:28.0496617Z\"}"),
            ["School:ValidateSchoolOwnership"] = new(
                "Confirm that the current user is allowed to access the target school.",
                "{\"success\":true,\"message\":\"School ownership validated successfully.\",\"data\":true,\"timestamp\":\"2026-04-27T13:20:28.6808160Z\"}"),
            ["School:GetActiveSchoolsForStudentRegistration"] = new(
                "List active schools that are available to public student registration flows.",
                "{\"success\":true,\"message\":\"Active schools fetched successfully.\",\"data\":[{\"schoolPublicId\":\"cf3b93f3-00f5-4ae8-93e9-4cd5f7a5aabc\",\"schoolName\":\"Shree Maheshwori Secondary School\"}],\"timestamp\":\"2026-04-27T13:18:47.2562428Z\"}"),
            ["Teacher:GetQualifications"] = new(
                "List the supported teacher qualification enum values.",
                "{\"success\":true,\"message\":\"Qualifications fetched successfully.\",\"data\":[\"Intermediate\",\"Bachelors\",\"Masters\",\"PhD\",\"Diploma\",\"Other\"],\"timestamp\":\"2026-04-27T13:19:32.4273342Z\"}"),
            ["SuperAdmin:GetSuperAdminDashboard"] = new(
                "Return the seeded superadmin dashboard aggregates and recent school registration activity.",
                "{\"success\":true,\"message\":\"Dashboard retrieved successfully.\",\"data\":{\"totalSchools\":1,\"pendingVerificationSchools\":0,\"activeSchools\":1,\"rejectedSchools\":0,\"suspendedSchools\":0,\"totalSchoolAdmins\":1,\"pendingSchoolAdminRequests\":0,\"pendingSchoolCodeChangeRequests\":0,\"pendingAuditLogAccessRequests\":0,\"recentSchoolRegistrations\":[{\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"schoolPublicId\":\"cf3b93f3-00f5-4ae8-93e9-4cd5f7a5aabc\",\"schoolName\":\"Shree Maheshwori Secondary School\",\"email\":\"samir.baral5180@gmail.com\",\"phoneNumber\":\"9816607597\",\"cityName\":\"Pokhara\",\"logoFileId\":\"ca430fe4-a413-4bab-89d9-e7e299ccd356\",\"isSchoolEmailVerified\":true,\"isAdminEmailVerified\":true,\"createdAt\":\"2026-04-16T05:05:42.5692988\",\"adminName\":\"Sandeep Wagle\",\"adminPhoneNumber\":\"9999999999\",\"adminEmail\":\"botid422@gmail.com\"}],\"pendingSchools\":[],\"recentSchoolAdminRequests\":[],\"recentAuditLogRequests\":[]},\"timestamp\":\"2026-04-27T14:55:37.7268657Z\"}"),
            ["AuditLog:GetLogs"] = new(
                "List audit log records visible to the superadmin, including an empty result set when no logs exist.",
                "{\"success\":true,\"message\":\"Audit logs fetched successfully.\",\"data\":[],\"timestamp\":\"2026-04-27T14:55:37.6647391Z\"}"),
            ["AcademicYear:GetAll"] = new(
                "List academic years for the selected school.",
                "{\"success\":true,\"message\":\"Academic years fetched successfully.\",\"data\":[{\"id\":\"205c1efc-da51-46ab-8e3c-b329da47f882\",\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"name\":\"academic 26-27\",\"startDate\":\"2026-04-16\",\"endDate\":\"2027-04-16\",\"status\":\"Published\",\"publishedAt\":\"2026-04-16T10:55:24.7687018\",\"publishedByUserId\":\"a4d697ca-a5cc-45f5-81e8-4daa47229788\",\"closedAt\":null,\"closedByUserId\":null}],\"timestamp\":\"2026-04-27T14:55:32.9244566Z\"}"),
            ["AcademicYear:GetActive"] = new(
                "Return the currently published academic year for the selected school.",
                "{\"success\":true,\"message\":\"Active academic year fetched successfully.\",\"data\":{\"id\":\"205c1efc-da51-46ab-8e3c-b329da47f882\",\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"name\":\"academic 26-27\",\"startDate\":\"2026-04-16\",\"endDate\":\"2027-04-16\",\"status\":\"Published\"},\"timestamp\":\"2026-04-27T14:55:33.2107001Z\"}"),
            ["BellSchedule:GetDaySchedules"] = new(
                "List the bell schedule days for the active academic year, including configured slots for working days.",
                "{\"success\":true,\"message\":\"Bell schedules fetched successfully.\",\"data\":[{\"bellScheduleDayId\":\"269fdaa2-4070-4024-a272-114d7ed4a079\",\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"academicYearId\":\"205c1efc-da51-46ab-8e3c-b329da47f882\",\"weekday\":\"Sunday\",\"isWorkingDay\":false,\"slots\":[]},{\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"academicYearId\":\"205c1efc-da51-46ab-8e3c-b329da47f882\",\"weekday\":\"Monday\",\"isWorkingDay\":true,\"slots\":[{\"bellScheduleSlotId\":\"ded1d4e5-3682-4ece-a233-1d4fa0c9eccf\",\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"slotOrder\":1,\"slotType\":\"Assembly\",\"teachingPeriodNumber\":null,\"startTime\":\"10:00:00\",\"endTime\":\"10:15:00\"}]}],\"timestamp\":\"2026-04-27T15:02:54.9930009Z\"}"),
            ["BellSchedule:GetDayScheduleById"] = new(
                "Get one bell schedule day with all configured slots.",
                "{\"success\":true,\"message\":\"Bell schedule day fetched successfully.\",\"data\":{\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"schoolId\":\"bc880d69-ad5d-441c-a082-edb7bfbc1bd5\",\"academicYearId\":\"205c1efc-da51-46ab-8e3c-b329da47f882\",\"weekday\":\"Monday\",\"isWorkingDay\":true,\"slots\":[{\"bellScheduleSlotId\":\"ded1d4e5-3682-4ece-a233-1d4fa0c9eccf\",\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"slotOrder\":1,\"slotType\":\"Assembly\",\"teachingPeriodNumber\":null,\"startTime\":\"10:00:00\",\"endTime\":\"10:15:00\"},{\"bellScheduleSlotId\":\"8d951662-c3b1-44d9-93fa-f7416bd6b2b3\",\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"slotOrder\":2,\"slotType\":\"Teaching\",\"teachingPeriodNumber\":1,\"startTime\":\"10:15:00\",\"endTime\":\"11:00:00\"}]},\"timestamp\":\"2026-04-27T15:04:18.6487654Z\"}"),
            ["BellSchedule:GetSlotsByDay"] = new(
                "List the slots configured for a bell schedule day.",
                "{\"success\":true,\"message\":\"Bell schedule slots fetched successfully.\",\"data\":[{\"bellScheduleSlotId\":\"ded1d4e5-3682-4ece-a233-1d4fa0c9eccf\",\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"slotOrder\":1,\"slotType\":\"Assembly\",\"teachingPeriodNumber\":null,\"startTime\":\"10:00:00\",\"endTime\":\"10:15:00\"},{\"bellScheduleSlotId\":\"8d951662-c3b1-44d9-93fa-f7416bd6b2b3\",\"bellScheduleDayId\":\"f509475d-f991-4b0e-b494-0adffdf38bd3\",\"slotOrder\":2,\"slotType\":\"Teaching\",\"teachingPeriodNumber\":1,\"startTime\":\"10:15:00\",\"endTime\":\"11:00:00\"}],\"timestamp\":\"2026-04-27T15:04:14.1881131Z\"}"),
            ["BellSchedule:ValidateDayOwnership"] = new(
                "Confirm that a bell schedule day belongs to the target school.",
                "{\"success\":true,\"message\":\"Bell schedule day ownership validated successfully.\",\"data\":true,\"timestamp\":\"2026-04-27T15:04:29.1393533Z\"}"),
            ["BellSchedule:ValidateSlotOwnership"] = new(
                "Confirm that a bell schedule slot belongs to the target school.",
                "{\"success\":true,\"message\":\"Bell schedule slot ownership validated successfully.\",\"data\":true,\"timestamp\":\"2026-04-27T15:06:11.6171137Z\"}"),
            ["Timetable:GetSectionTimetable"] = new(
                "List timetable entries for a section. In the current verified flow, the route returns an empty list because no entries exist yet for the supplied section context.",
                "{\"success\":true,\"message\":\"Section timetable fetched successfully.\",\"data\":[],\"timestamp\":\"2026-04-27T15:04:18.6227185Z\"}"),
            ["Timetable:GetTeacherTimetable"] = new(
                "List timetable entries assigned to a teacher. In the current verified flow, the route returns an empty list because no timetable entries are assigned to the sampled teacher yet.",
                "{\"success\":true,\"message\":\"Teacher timetable fetched successfully.\",\"data\":[],\"timestamp\":\"2026-04-27T15:06:01.7950796Z\"}")
        };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var controller = context.ApiDescription.ActionDescriptor.RouteValues["controller"];
        var action = context.MethodInfo.Name;

        if (string.IsNullOrWhiteSpace(controller) || !Docs.TryGetValue($"{controller}:{action}", out var doc))
        {
            return;
        }

        operation.Summary = doc.Summary;
        operation.Description = "Verified locally against the running API on 2026-04-27.";

        if (!operation.Responses.TryGetValue("200", out var response))
        {
            response = new OpenApiResponse { Description = "Successful response" };
            operation.Responses["200"] = response;
        }

        if (response.Content.Count == 0)
        {
            response.Content["application/json"] = new OpenApiMediaType();
        }

        foreach (var mediaType in response.Content.Values)
        {
            mediaType.Example = OpenApiAnyFactory.CreateFromJson(doc.ExampleJson);
        }
    }
}
