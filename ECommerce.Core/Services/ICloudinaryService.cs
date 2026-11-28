namespace ECommerce.Core.Services
{
    public interface ICloudinaryService
    {
        /// <summary>
        /// Dosyayı Cloudinary'ye yükler. Aynı hash varsa mevcut olanı döner (deduplication otomatik)
        /// </summary>
        Task<CloudinaryUploadResult> UploadAsync(
            Stream stream,
            string originalFileName,
            string? folder = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cloudinary'den dosya siler (opsiyonel, nadiren kullanılır)
        /// </summary>
        Task DeleteAsync(string publicId);
    }

    public record CloudinaryUploadResult(
        string PublicId,      // örneğin: ecommerce-media/abc123xyz
        string Url,           // tam HTTPS URL
        string SecureUrl,     // HTTPS (her zaman aynı)
        long Bytes,           // dosya boyutu
        string Format,        // jpg, png, pdf vs.
        bool IsNewlyCreated   // true = yeni yüklendi, false = deduplication ile reuse edildi
    );    
}

