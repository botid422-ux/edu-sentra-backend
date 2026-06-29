using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class FeeHeadUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FeeFrequencyType FrequencyType { get; set; }
    public string Currency { get; set; } = "USD";
    public bool IsActive { get; set; } = true;
}

public class FeeHeadDto
{
    public string FeeHeadId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FeeFrequencyType FrequencyType { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
