using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Services
{
    public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(
            IConfiguration configuration,
            ILogger<CloudinaryService> logger)
        {
            var account = new Account(
                configuration["Cloudinary:CloudName"],
                configuration["Cloudinary:ApiKey"],
                configuration["Cloudinary:ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
            _logger = logger;
        }

        /// <summary>
        /// Upload 1 ảnh lên Cloudinary
        /// </summary>
        public async Task<string?> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("File upload is null or empty");
                return null;
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                _logger.LogWarning($"File {file.FileName} exceeds 5MB limit");
                throw new Exception("File quá lớn! Tối đa 5MB");
            }

            // Validate file type
            var allowedTypes = new[] { "image/jpeg", "image/jpg",
                                      "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
            {
                throw new Exception("Chỉ chấp nhận file ảnh (JPG, PNG, GIF, WEBP)");
            }

            try
            {
                using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "phunam-marketplace/products", // Tổ chức theo folder
                    Transformation = new Transformation()
                        .Width(1200)
                        .Height(1200)
                        .Crop("limit")
                        .Quality("auto:good")
                        .FetchFormat("auto"),
                    PublicId = $"product_{Guid.NewGuid()}" // Unique ID
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.Error != null)
                {
                    _logger.LogError($"Cloudinary error: {uploadResult.Error.Message}");
                    throw new Exception("Lỗi upload ảnh: " + uploadResult.Error.Message);
                }

                _logger.LogInformation($"Successfully uploaded {file.FileName} to Cloudinary");
                return uploadResult.SecureUrl.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error uploading {file.FileName}");
                throw;
            }
        }

        /// <summary>
        /// Upload nhiều ảnh cùng lúc
        /// </summary>
        public async Task<List<string>> UploadMultipleImagesAsync(
            List<IFormFile> files,
            int maxImages = 10)
        {
            if (files == null || files.Count == 0)
            {
                return new List<string>();
            }

            // Giới hạn số lượng ảnh
            if (files.Count > maxImages)
            {
                throw new Exception($"Chỉ được upload tối đa {maxImages} ảnh");
            }

            var urls = new List<string>();
            var tasks = new List<Task<string?>>();

            foreach (var file in files)
            {
                tasks.Add(UploadImageAsync(file));
            }

            var results = await Task.WhenAll(tasks);

            foreach (var url in results)
            {
                if (!string.IsNullOrEmpty(url))
                {
                    urls.Add(url);
                }
            }

            return urls;
        }

        /// <summary>
        /// Xóa ảnh trên Cloudinary
        /// </summary>
        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            try
            {
                // Lấy publicId từ URL
                var uri = new Uri(imageUrl);
                var segments = uri.Segments;
                var fileName = Path.GetFileNameWithoutExtension(
                    segments[segments.Length - 1]);
                var folder = string.Join("", segments[^3..^1]).TrimEnd('/');
                var publicId = $"{folder}/{fileName}";

                var deletionParams = new DeletionParams(publicId);
                var result = await _cloudinary.DestroyAsync(deletionParams);

                return result.Result == "ok";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting image: {imageUrl}");
                return false;
            }
        }

        /// <summary>
        /// Tạo thumbnail từ ảnh gốc
        /// </summary>
        public string GetThumbnailUrl(string originalUrl,
            int width = 300, int height = 300)
        {
            if (string.IsNullOrEmpty(originalUrl))
                return string.Empty;

            // Cloudinary cho phép transform URL trực tiếp
            return originalUrl.Replace("/upload/",
                $"/upload/w_{width},h_{height},c_fill,q_auto/");
        }
    }
}
