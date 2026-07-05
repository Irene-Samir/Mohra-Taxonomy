using Microsoft.AspNetCore.Http;

namespace El_3ear.Services.Interfaces
{
    public interface IFileService
    {
        /// <summary>
        /// Upload image to a specific folder and return its relative path.
        /// </summary>
        Task<string> UploadImageAsync(IFormFile file, string folderName);

        /// <summary>
        /// Delete image from wwwroot.
        /// </summary>
        void DeleteImage(string imagePath);
    }
}