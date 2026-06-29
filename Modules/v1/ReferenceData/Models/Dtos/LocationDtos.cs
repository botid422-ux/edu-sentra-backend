namespace SchoolManagement.Modules.v1.ReferenceData.Models.Dtos;

public class CountryListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class StateListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string CountryId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class CityListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string StateId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class LocationQueryDto
{
    public string? CountryId { get; set; }
    public string? StateQuery { get; set; }
    public string? CityQuery { get; set; }
}
