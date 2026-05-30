using System;
using System.Collections.Generic;

namespace SQL_в_Entity_Framework_Core;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public short PublishYear { get; set; }

    public decimal Price { get; set; }

    public int Pages { get; set; }

    public bool IsAvailable { get; set; }

    public string? Genre { get; set; }

    public double? Rating { get; set; }
}
