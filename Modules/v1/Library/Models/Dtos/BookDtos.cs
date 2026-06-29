namespace SchoolManagement.Modules.v1.Library.Models.Dtos;

public class BookUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; }
    public string? ShelfCode { get; set; }
    public bool IsActive { get; set; } = true;
}

public class BookQuantityAdjustDto
{
    public int Quantity { get; set; }
}

public class BookDto
{
    public string BookId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public string? Isbn { get; set; }
    public int Quantity { get; set; }
    public string? ShelfCode { get; set; }
    public bool IsActive { get; set; }
    public int ActiveIssuedCount { get; set; }
    public int AvailableCount { get; set; }
}
