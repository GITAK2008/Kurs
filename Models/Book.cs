using System;
using System.Collections.Generic;

namespace Kurs.Models;

public partial class Book
{
    public string BookCipher { get; set; } = null!;

    public string? FirstAuthor { get; set; }

    public string BookName { get; set; } = null!;

    public int? YearOfPublication { get; set; }

    public int BookPrice { get; set; }

    public int NumberOfCopies { get; set; }

    public int PublisherId { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public virtual Publisher Publisher { get; set; } = null!;
}
