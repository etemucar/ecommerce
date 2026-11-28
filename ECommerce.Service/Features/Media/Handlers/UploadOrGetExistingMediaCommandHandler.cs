using MediatR;
using ECommerce.Core.Services;
using ECommerce.Core.Repository;
using ECommerce.Core.Data;
using ECommerce.Core.Common.Utils;
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Features.Commands;
using Microsoft.Extensions.Logging;
using AutoMapper;

namespace ECommerce.Service.Features.Handlers
{

    public sealed class UploadOrGetExistingMediaCommandHandler
        : IRequestHandler<UploadOrGetExistingMediaCommand, MediaResponse>
    {
        private readonly ICloudinaryService _cloudinary;
        private readonly IRepository<Core.Model.Media> _mediaRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UploadOrGetExistingMediaCommandHandler> _logger;
        private readonly IMapper _mapper;

        public UploadOrGetExistingMediaCommandHandler(
            ICloudinaryService cloudinary,
            IRepository<Core.Model.Media> mediaRepository,
            IUnitOfWork unitOfWork,
            ILogger<UploadOrGetExistingMediaCommandHandler> logger,
            IMapper mapper            
        )
        {
            _cloudinary = cloudinary;
            _mediaRepository = mediaRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<MediaResponse> Handle(UploadOrGetExistingMediaCommand request, CancellationToken ct)
        {
            if (request.FileStream == null && string.IsNullOrWhiteSpace(request.Url))
                throw new ArgumentException("FileStream veya Url gereklidir.");

            var (stream, fileName, contentType) = await ResolveStreamAsync(request, ct);

            try
            {
                // 3. Hash hesapla → deduplication
                stream.Seek(0, SeekOrigin.Begin);
                var hash = await Utilities.ComputeSha256Async(stream);
                stream.Seek(0, SeekOrigin.Begin);

                var existing = await _mediaRepository.FindOneAsync(m => m.Hash == hash, asNoTracking: true);
                if (existing != null)
                {
                    _logger.LogInformation("Media reuse edildi: {MediaId}", existing.Id);

                    var responseExisting = _mapper.Map<MediaResponse>(existing);
                    responseExisting.IsCreated = true;
                    responseExisting.Message = "created";

                    return responseExisting;
                }

                var uploadResult = await _cloudinary.UploadAsync(
                    stream: stream,
                    originalFileName: fileName,
                    folder: DetermineFolder(contentType, fileName),
                    ct: ct
                );

                var media = _mapper.Map<Core.Model.Media>(request);
                media.Url = uploadResult.Url;
                media.Size = uploadResult.Bytes;
                media.FileExtention = uploadResult.Format;
                media.Hash = hash;

                await _mediaRepository.AddAsync(media);

                _logger.LogInformation("Yeni media oluşturuldu: {MediaId}", media.Id);

                var response = _mapper.Map<MediaResponse>(media);
                response.IsCreated = true;
                response.Message = "created";

                return response;

            }
            finally
            {
                // Eğer Url'den geldiyse stream'i kapat
                if (stream != request.FileStream)
                    stream?.Dispose();
            }
        }

        private static async Task<(Stream stream, string fileName, string contentType)> ResolveStreamAsync(
            UploadOrGetExistingMediaCommand request,
            CancellationToken ct)
        {
            if (request.FileStream != null)
            {
                request.FileStream.Seek(0, SeekOrigin.Begin);
                return (
                    request.FileStream,
                    request.FileName ?? "upload",
                    Utilities.MapMimeTypeToMediaType(request.MimeType ?? "image/jpeg")
                );
            }

            if (!string.IsNullOrWhiteSpace(request.Url))
            {
                var client = new HttpClient();
                var response = await client.GetAsync(request.Url, ct);
                response.EnsureSuccessStatusCode();

                var stream = await response.Content.ReadAsStreamAsync(ct);
                var fileName = Path.GetFileName(new Uri(request.Url).LocalPath) ?? "download";
                var contentType = response.Content.Headers.ContentType?.MediaType?? Utilities.MapMimeTypeToMediaType(request.MimeType ?? "image/jpeg");

                return (stream, fileName, contentType);
            }

            throw new InvalidOperationException("Geçerli bir içerik bulunamadı.");
        }

        private static string DetermineFolder(string contentType, string fileName)
        {
            var mime = (contentType ?? "").ToLowerInvariant();
            var ext = (Path.GetExtension(fileName) ?? "").ToLowerInvariant();

            if (mime.StartsWith("image/") || new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".bmp", ".tif", ".tiff" }.Contains(ext))
                return "product-images";

            if (mime == "application/pdf" || new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt" }.Contains(ext))
                return "product-docs";

            if (mime.StartsWith("video/") || new[] { ".mp4", ".webm", ".mov", ".avi", ".mkv" }.Contains(ext))
                return "product-videos";

            if (mime.StartsWith("audio/"))
                return "product-audio";

            return "product-others";
        }        
    } 

}

