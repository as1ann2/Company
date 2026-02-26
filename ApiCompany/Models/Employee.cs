using System;
using System.Collections.Generic;

namespace ApiCompany.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? PhotoUrl { get; set; }

    public int? DepartmentId { get; set; }

    public int? PositionId { get; set; }

    public virtual Department? Department { get; set; }

    public virtual ICollection<EmployeeHoliday> EmployeeHolidays { get; set; } = new List<EmployeeHoliday>();

    public virtual Position? Position { get; set; }

    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
