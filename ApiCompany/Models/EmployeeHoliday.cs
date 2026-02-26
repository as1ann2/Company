using System;
using System.Collections.Generic;

namespace ApiCompany.Models;

public partial class EmployeeHoliday
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }

    public DateOnly? Date { get; set; }

    public string Description { get; set; } = null!;

    public virtual Employee? Employee { get; set; }
}
