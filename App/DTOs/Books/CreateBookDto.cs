using System;

namespace App.DTOs.Books;

public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int PublicationYear { get; set; }

    public int AuthorId { get; set; }
}