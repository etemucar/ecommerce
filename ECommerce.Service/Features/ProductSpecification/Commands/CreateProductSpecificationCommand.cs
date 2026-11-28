using Ecommerce.Core.Common.Behaviors;
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Features.Shared;
using MediatR;

namespace ECommerce.Service.Features.Commands;

public record CreateProductSpecificationCommand(
    string Name,
    string? Description,
    string Brand,
    string ProductNumber,
    bool IsBundle,
    string Version,
    
    List<CharacteristicModel> Characteristics,
    List<AttachmentModel> Attachments,
    List<BundledProductSpecificationModel> BundledProductSpecs,
    List<RelatedPartyModel> RelatedParties) : IRequest<ProductSpecificationResponse>, ITransactionalRequest;
