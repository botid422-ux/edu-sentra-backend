namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class ClassFeeStructureItemUpsertDto
{
    public string FeeHeadId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int GraceDays { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ClassFeeStructureUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public List<ClassFeeStructureItemUpsertDto> Items { get; set; } = [];
}

public class ClassFeeStructureItemDto
{
    public string ClassFeeStructureItemId { get; set; } = string.Empty;
    public string FeeHeadId { get; set; } = string.Empty;
    public string FeeHeadName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int GraceDays { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ClassFeeStructureDto
{
    public string ClassFeeStructureId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<ClassFeeStructureItemDto> Items { get; set; } = [];
}
