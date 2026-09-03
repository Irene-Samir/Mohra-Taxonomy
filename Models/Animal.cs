using System;
using System.Collections.Generic;

namespace El_3ear.Models;

public partial class Animal
{
    public int Id { get; set; }
       public int GbifKey { get; set; }   // جديد
    public string Name { get; set; } = null!;

    public string? Description { get; set; }
    public string? ScientificName { get; set; }

    public string? Habitat { get; set; }

    public string? Diet { get; set; }

    public int CategoryId { get; set; }

    public virtual ICollection<AnimalImage> AnimalImages { get; set; } = new List<AnimalImage>();
    public virtual ICollection<FavoriteAnimal> FavoriteAnimals { get; set; } = new List<FavoriteAnimal>();

    public virtual Category Category { get; set; } = null!;
}
