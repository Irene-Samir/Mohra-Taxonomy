namespace El_3ear.Dtos
{
    public class AnimalImageDto
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; } = null!;

        public string? Description { get; set; }
    }
    public class UploadAnimalImageDto
    {
        public IFormFile Image { get; set; } = null!;

        public string? Description { get; set; }
    }
}
