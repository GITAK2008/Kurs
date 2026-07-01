using System;
using System.Collections.Generic;

namespace Kurs.Models;

public partial class Reader
{
    public int ReaderId { get; set; }

    public string? ReaderFullName { get; set; }

    public string? ReaderAddress { get; set; }

    public string? ReaderPhone { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
