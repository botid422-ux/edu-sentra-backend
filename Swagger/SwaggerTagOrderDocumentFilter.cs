using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SchoolManagement.Swagger;

public class SwaggerTagOrderDocumentFilter : IDocumentFilter
{
    private static readonly string[] TagOrder =
 [
    "Auth",
    "Foundation",
    "School Registration",
    "Academic Setup",
    "Teacher",
    "Student",
    "Enrollment",
    "Timetable",
    "Attendance",
    "Exams & Results",
    "Fees & Payments",
    "Content & Events",
    "Library",
    "System"
  ];

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Tags == null || swaggerDoc.Tags.Count == 0)
            return;

        swaggerDoc.Tags = swaggerDoc.Tags
            .OrderBy(t =>
            {
                var index = Array.IndexOf(TagOrder, t.Name);
                return index == -1 ? int.MaxValue : index;
            })
            .ThenBy(t => t.Name)
            .ToList();
    }
}
