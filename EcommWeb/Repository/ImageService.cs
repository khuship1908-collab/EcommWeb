
namespace EcommWeb.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ImageService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

       

        public void DeleteImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return;


            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return the relative path to save in DB
            return "/Uploads/" + uniqueFileName;
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return false;

            // Convert URL to full physical path
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));

            if (File.Exists(filePath))
            {
                try
                {
                    // Use Task.Run to run the I/O delete operation asynchronously
                    await Task.Run(() => File.Delete(filePath));
                    return true;
                }
                catch (Exception)
                {
                    // Optionally log error
                    return false;
                }
            }

            return false;
        }

        public async Task<string> UpdateImageAsync(IFormFile newImage, string oldImagePath)
        {
            // Delete the old image
            if (!string.IsNullOrEmpty(oldImagePath))
            {
                DeleteImage(oldImagePath);
            }

            // Upload the new image
            return await UploadImageAsync(newImage);
        }

    }




}

   

