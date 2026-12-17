using System; 

namespace App.DTOs.Books;
public class SearchBookDto
{
    
    public string? Keyword { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public int? PublicationYear { get; set; }
    
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
    
    public string SortBy { get; set; } = "Id";

    public bool SortDescending { get; set; } = false;
}