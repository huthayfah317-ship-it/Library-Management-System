using System;

namespace App.DTOs.Authors;

public class AuthorDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Biography { get; set; } = string.Empty;
}