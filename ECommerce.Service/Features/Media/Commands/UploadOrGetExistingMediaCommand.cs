using MediatR;
using ECommerce.Service.Dto.Response;
using Ecommerce.Core.Common.Behaviors;

namespace ECommerce.Service.Features.Commands;

public record UploadOrGetExistingMediaCommand(
    Stream FileStream,
    string FileName,
    string Name,
    string MimeType,
    string? Url = null,
    string? Description = null
) : IRequest<MediaResponse>, ITransactionalRequest;