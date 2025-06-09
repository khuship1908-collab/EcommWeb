namespace EcommWeb.Services
{
    public interface IImageService
    {
        Task<string> UploadImageAsync(IFormFile imageFile);
        void DeleteImage(string imagePath);
        Task<bool> DeleteImageAsync(string imageUrl);
        Task<string> UpdateImageAsync(IFormFile newImage, string oldImagePath);

    }
}
