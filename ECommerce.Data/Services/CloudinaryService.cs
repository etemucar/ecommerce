// ECommerce.Data/Services/CloudinaryService.cs
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Core.Services;
using ECommerce.Core.Utils;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Data.Services;

public sealed class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary _cloudinary;
    private readonly IRepository<Media> _mediaRepository;

    public CloudinaryService(IConfiguration configuration, IRepository<Media> mediaRepository)
    {
        var cloudName = configuration["CLOUDINARY_CLOUD_NAME"]
            ?? throw new InvalidOperationException("CLOUDINARY_CLOUD_NAME eksik");

        var apiKey = configuration["CLOUDINARY_API_KEY"]
            ?? throw new InvalidOperationException("CLOUDINARY_API_KEY eksik");

        var apiSecret = configuration["CLOUDINARY_API_SECRET"]
            ?? throw new InvalidOperationException("CLOUDINARY_API_SECRET eksik");

        var account = new Account(cloudName, apiKey, apiSecret);
        _cloudinary = new Cloudinary(account)
        {
            Api = { Secure = true }
        };
        _mediaRepository = mediaRepository;
    }

    public async Task<CloudinaryUploadResult> UploadAsync(
        Stream stream,
        string originalFileName,
        string? folder = null,
        CancellationToken ct = default)
    {
        // 1. Hash hesapla (SHA256)
        stream.Seek(0, SeekOrigin.Begin);
        var hash = await Utilities.ComputeSha256Async(stream);
        stream.Seek(0, SeekOrigin.Begin);

        // 2. Aynı hash varsa DB'den bul → reuse
        var existingMedia = await _mediaRepository.FindOneAsync(m => m.Hash == hash, asNoTracking: true);
        if (existingMedia != null)
        {
            return new CloudinaryUploadResult(
                PublicId: ExtractPublicIdFromUrl(existingMedia.Url),
                Url: existingMedia.Url,
                SecureUrl: existingMedia.Url,
                Bytes: existingMedia.Size ?? 0,
                Format: existingMedia.FileExtention ?? Path.GetExtension(originalFileName).TrimStart('.'),
                IsNewlyCreated: false
            );
        }

        // 3. Yeni dosya → Cloudinary'ye yükle
        var baseName = Path.GetFileNameWithoutExtension(originalFileName);
        var publicId = string.IsNullOrWhiteSpace(folder)
            ? $"{baseName}_{Guid.NewGuid():N}"
            : $"{folder.Trim('/')}/{baseName}_{Guid.NewGuid():N}";

        var result = await _cloudinary.UploadAsync(
            new RawUploadParams
            {
                File = new FileDescription(originalFileName, stream),
                PublicId = publicId,
                Overwrite = false,
                UseFilenameAsDisplayName = true
            },
            type: "auto",
            cancellationToken: ct);

        if (result.Error != null)
            throw new InvalidOperationException($"Cloudinary upload hatası: {result.Error.Message}");

        return new CloudinaryUploadResult(
            PublicId: result.PublicId ?? publicId,
            Url: result.SecureUrl?.ToString() ?? result.Url!.ToString(),
            SecureUrl: result.SecureUrl!.ToString(),
            Bytes: result.Bytes,
            Format: result.Format ?? Path.GetExtension(originalFileName).TrimStart('.'),
            IsNewlyCreated: true
        );
    }


    private static string ExtractPublicIdFromUrl(string url)
    {
        try
        {
            var uri = new Uri(url);
            var segments = uri.Segments;
            return string.Join("", segments.Skip(2)).Trim('/'); // cloudinary url yapısına göre
        }
        catch
        {
            return "unknown";
        }
    }

    public async Task DeleteAsync(string publicId)
    {
        var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId));  // ← SADECE 1 ARGUMENT!

        if (result.Error != null)
            throw new InvalidOperationException($"Cloudinary silme hatası: {result.Error.Message}");
    }
}