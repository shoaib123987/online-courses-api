using System;
using System.Collections.Generic;

namespace Online_Courses.Models;

public partial class Purchase
{
    public int PurchaseId { get; set; }

    public int UserId { get; set; }

    public int CourseId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public string? TransactionId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public int? CnameId { get; set; }

    public virtual Course? Cname { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Register User { get; set; } = null!;
}
