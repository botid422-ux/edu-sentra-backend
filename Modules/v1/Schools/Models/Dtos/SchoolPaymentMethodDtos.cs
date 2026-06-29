using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class CreateSchoolPaymentMethodRequestDto
{
    public string Name { get; set; } = string.Empty;
    public SchoolPaymentMethodType MethodType { get; set; }
    public string? AccountName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Instructions { get; set; }
    public string? QrFileId { get; set; }
}

public class UpdateSchoolPaymentMethodRequestDto
{
    public string Name { get; set; } = string.Empty;
    public SchoolPaymentMethodType MethodType { get; set; }
    public string? AccountName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Instructions { get; set; }
    public string? QrFileId { get; set; }
    public bool IsActive { get; set; }
}

public class SchoolPaymentMethodDto
{
    public string PaymentMethodId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public SchoolPaymentMethodType MethodType { get; set; }
    public string? AccountName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Instructions { get; set; }
    public string? QrFileId { get; set; }
    public bool IsActive { get; set; }
}
