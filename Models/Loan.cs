using System;
using System.Collections.Generic;

namespace Kurs.Models;

public partial class Loan
{
    public int ReaderId { get; set; }

    public string BookCipher { get; set; } = null!;

    public DateTime DateOfIssue { get; set; }

    public string Signature { get; set; } = null!;

    public int LoanId { get; set; }

    public virtual Book BookCipherNavigation { get; set; } = null!;

    public virtual Reader Reader { get; set; } = null!;
}
