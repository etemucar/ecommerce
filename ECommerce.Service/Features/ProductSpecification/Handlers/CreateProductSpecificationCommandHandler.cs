using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Service.Dto.Response;
using ECommerce.Core.Converter;
using ECommerce.Core.Data;
using ECommerce.Service.Features.Shared;
using ECommerce.Service.Features.Commands;

namespace ECommerce.Service.Features.Handlers
{
    public class CreateProductSpecificationCommandHandler : IRequestHandler<CreateProductSpecificationCommand, ProductSpecificationResponse>
    {
        private readonly IRepository<ProductSpec> _productSpecRepository;
        private readonly IRepository<Media> _mediaRepository;
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateProductSpecificationCommandHandler> _logger;


        public CreateProductSpecificationCommandHandler(
            IRepository<ProductSpec> productSpecRepository,
            IRepository<Media> mediaRepository,
            IMediator mediator,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateProductSpecificationCommandHandler> logger
        )
        {
            _productSpecRepository = productSpecRepository;
            _mediaRepository = mediaRepository;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProductSpecificationResponse> Handle(CreateProductSpecificationCommand request, CancellationToken ct)
        {
            _logger.LogInformation("Ürün spesifikasyonu oluşturuluyor: {Name}", request.Name);
    
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);

            var productSpec = _mapper.Map<ProductSpec>(request);
            var productSpecExists = await _productSpecRepository.FindOneAsync(x => x.ProductSpecCd == productSpec.ProductSpecCd, asNoTracking: true, ct : ct);
            if (productSpecExists != null)
                throw new InvalidOperationException($"Bu isimde bir ürün zaten mevcut: {request.Name}");

            productSpec.OrganizationId = StringExtension.ToInt32(request.RelatedParties[0].PartyOrPartyRole.Id);
            await _productSpecRepository.AddAsync(productSpec, ct : ct);
            
            if (request.Attachments?.Any() == true)
            {
                var attachmentsToAdd = new List<AttachmentModel>();

                foreach (var att in request.Attachments)
                {
                    if (string.IsNullOrWhiteSpace(att.Url))
                        continue; // Url yoksa geç

                    var media = _mapper.Map<UploadOrGetExistingMediaCommand>(att);
                    var mediaResult = await _mediator.Send(media, ct);

                    await _mediator.Send(new AttachMediaToEntityCommand(
                        MediaId: StringExtension.ToInt32(mediaResult.Id),
                        EntityType: "ProductSpec",
                        EntityId: productSpec.Id,
                        Description: att.Description,
                        Priority: 0,
                        IsDefault: 0
                    ), ct);
                }

            }

            if (request.Characteristics?.Any() == true)
            {
                foreach (var charModel in request.Characteristics)
                {
                    var cmd = _mapper.Map<AddCharacteristicCommand>(charModel);
                    await _mediator.Send(cmd, ct);
                }
            }


            _logger.LogInformation("Ürün spesifikasyonu ve attachment'lar başarıyla oluşturuldu: {ProductSpecCd}", productSpec.ProductSpecCd);

            return _mapper.Map<ProductSpecificationResponse>(productSpec);
        }


    }
}