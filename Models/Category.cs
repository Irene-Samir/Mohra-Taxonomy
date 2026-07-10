using System;
using System.Collections.Generic;

namespace El_3ear.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? ParentId { get; set; }
    public string? Description { get; set; }
    public string ImageUrl { get; set; } = null!;
    public string Rank { get; set; } = null!;

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();
    public virtual ICollection<FavoriteCategory> FavoriteCategories { get; set; } = new List<FavoriteCategory>();
    public virtual Category? Parent { get; set; }
}
