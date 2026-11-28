// ECommerce.Service/Features/ProductSpecification/Handlers/GetProductSpecificationQueryHandler.cs
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using Microsoft.EntityFrameworkCore;
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Features.Queries;
using ECommerce.Core.Exceptions;

namespace ECommerce.Service.Features.Handlers
{
    public class GetProductSpecificationQueryHandler 
        : IRequestHandler<GetProductSpecificationQuery, ProductSpecificationResponse>
    {
        private readonly IRepository<ProductSpec> _productSpecRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductSpecificationQueryHandler> _logger;

        public GetProductSpecificationQueryHandler(
            IRepository<ProductSpec> productSpecRepository,
            IMapper mapper,
            ILogger<GetProductSpecificationQueryHandler> logger)
        {
            _productSpecRepository = productSpecRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProductSpecificationResponse> Handle(
            GetProductSpecificationQuery request, 
            CancellationToken ct)
        {
            var productSpec = await _productSpecRepository.FindOneAsync(
                predicate: x => x.Id == request.Id,
                asNoTracking: true,
                ct: ct);

            if (productSpec == null)
                throw new NotFoundException<ProductSpec>(request.Id);

            _logger.LogInformation("ProductSpecification getirildi: {Id} - {Name}", productSpec.Id, productSpec.Name);

            return _mapper.Map<ProductSpecificationResponse>(productSpec);
        }
    }    
}

