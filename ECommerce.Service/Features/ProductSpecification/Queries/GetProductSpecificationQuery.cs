using MediatR;
using ECommerce.Service.Dto.Response;

namespace ECommerce.Service.Features.Queries;

public class GetProductSpecificationQuery : IRequest<ProductSpecificationResponse>
{
    public long Id { get; set; }
}