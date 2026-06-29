using System.Text.Json.Serialization;

namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class CurrencyDto
{
    [JsonPropertyName("Country_Name")]
    public string CountryName { get; set; } = string.Empty;

    [JsonPropertyName("Currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("Currency_Name")]
    public string CurrencyName { get; set; } = string.Empty;

    [JsonPropertyName("Symbol")]
    public string Symbol { get; set; } = string.Empty;
}
