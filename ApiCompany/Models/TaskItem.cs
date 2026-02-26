using System;
using System.Collections.Generic;

namespace ApiCompany.Models;

public partial class TaskItem
{
    public int TaskId { get; set; }

    public string Description { get; set; } = null!;

    public string? Status { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? AssignedTo { get; set; }

    public virtual Employee? AssignedToNavigation { get; set; }
}
