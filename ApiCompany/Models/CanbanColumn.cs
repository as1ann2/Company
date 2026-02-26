using System;
using System.Collections.Generic;

namespace ApiCompany.Models;

public partial class CanbanColumn
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int OrderIndex { get; set; }
}
