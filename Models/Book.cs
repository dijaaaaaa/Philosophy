using System;
using System.Collections.Generic;

namespace Philospoher_Database.Models;

public partial class Book
{
    public int BookId { get; set; }

    public int? PhilosopherId { get; set; }

    public string? Title { get; set; }

    public int? PublicationYear { get; set; }

    public virtual Philosopher? Philosopher { get; set; }
}
