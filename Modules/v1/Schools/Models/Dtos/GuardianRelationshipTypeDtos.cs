namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class GuardianRelationshipTypeDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class CreateGuardianRelationshipTypeRequestDto
{
    public string Name { get; set; } = string.Empty;
}
