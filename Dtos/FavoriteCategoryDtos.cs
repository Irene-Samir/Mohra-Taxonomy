namespace El_3ear.Dtos
{
    public class FavoriteCategoryDtos
    {
        public class AddFavoriteCategoryDto
        {
            public int CategoryId { get; set; }
        }


        public class FavoriteCategoryDto
        {
            public int Id { get; set; }

            public int CategoryId { get; set; }

            public string CategoryName { get; set; } = null!;

            public DateTime CreatedAt { get; set; }
        }
    }
}