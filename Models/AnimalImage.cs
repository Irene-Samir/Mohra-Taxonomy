using System;
using System.Collections.Generic;

namespace El_3ear.Models;

public partial class AnimalImage
{
    public int Id { get; set; }

    public int AnimalId { get; set; }

    public string? ImageUrl { get; set; } = null!;

    public string? Description { get; set; }
    public string? Type { get; set; }
    public virtual Animal Animal { get; set; } = null!;
}
