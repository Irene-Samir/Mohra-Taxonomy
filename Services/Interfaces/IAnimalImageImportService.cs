namespace El_3ear.Services.Interfaces
{
    public interface IAnimalImageImportService
    {
        Task ImportGbifImagesAsync();
        Task ImportImagesForAllAnimalsAsync();

        Task ImportImagesForAnimalAsync(int animalId);
    }
}