using System;
using System.Collections.Generic;

namespace Philospoher_Database.Models;

public partial class Philosopher
{
    public int PhilosopherId { get; set; }

    public int? PhilosphySchoolId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? PlaceOfBirth { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public DateOnly? DateOfDeath { get; set; }

    public string? CaouseOfDeath { get; set; }

    public string? PlaceOfDeath { get; set; }

    public int? LifeSpan { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    public virtual PhilospohySchool? PhilosphySchool { get; set; }
}
