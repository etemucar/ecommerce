using Ecommerce.Core.Common.Behaviors;
using MediatR;

namespace ECommerce.Service.Features.Commands;

public record AttachMediaToEntityCommand(
    int MediaId,
    string EntityType,
    long EntityId,           // int yerine long (DB'de genelde bigint)
    string? Description = null,
    int Priority = 0,
    int IsDefault = 0   // int yerine bool
) : IRequest<Unit>, ITransactionalRequest;