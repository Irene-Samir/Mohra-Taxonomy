namespace El_3ear.Services.Interfaces
{
    public interface IWikimediaService
    {
        Task<List<string>> SearchImagesAsync(
            string scientificName,
            string type);
    }
}