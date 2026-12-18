using System;
using System.Collections.Generic;

namespace Philospoher_Database.Models;

public partial class PhilospohySchool
{
    public int PhilosophySchoolId { get; set; }

    public string? SchoolName { get; set; }

    public DateOnly? Founded { get; set; }

    public string? LocatedIn { get; set; }

    public virtual ICollection<Philosopher> Philosophers { get; set; } = new List<Philosopher>();
}
