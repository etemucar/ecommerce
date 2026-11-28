using MediatR;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Core.Data;
using ECommerce.Service.Features.Commands;
using Microsoft.Extensions.Logging;

namespace ECommerce.Service.Features.Handlers;

public class AttachMediaToEntityCommandHandler 
    : IRequestHandler<AttachMediaToEntityCommand, Unit>
{
    private readonly IRepository<MediaAttachment> _attachmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AttachMediaToEntityCommandHandler> _logger;

    public AttachMediaToEntityCommandHandler(
        IRepository<MediaAttachment> attachmentRepository,
        IUnitOfWork unitOfWork,
        ILogger<AttachMediaToEntityCommandHandler> logger)
    {
        _attachmentRepository = attachmentRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Unit> Handle(AttachMediaToEntityCommand request, CancellationToken ct)
    {
        // Şimdilik sadece ProductSpecification destekliyoruz
        if (request.EntityType != "ProductSpecification")
            throw new NotSupportedException($"EntityType '{request.EntityType}' desteklenmiyor.");


        var mediaAttachment = new MediaAttachment
        {
            MediaId = request.MediaId,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            Priority = request.Priority,
            IsDefault = request.IsDefault,
            MetaData = "",
            ValidFrom = DateOnly.MinValue,
            ValidThru = DateOnly.MaxValue
        };

        await _attachmentRepository.AddAsync(mediaAttachment);
        _logger.LogInformation("Media {MediaId} → {EntityType} {EntityId}'e eklendi. AttachmentType: {Type}", request.MediaId, request.EntityType, request.EntityId);
        
        return Unit.Value;        
        
    }
}