using MediatR;
using ECommerce.Core.Repository;
using ECommerce.Core.Base;
using ECommerce.Service.Features.Common.Queries;

namespace ECommerce.Service.Features.Common.Handlers;
public sealed class EntityExistsQueryHandler<TEntity> 
    : IRequestHandler<EntityExistsQuery<TEntity>, bool>
    where TEntity : ModelBase
{
    private readonly IRepository<TEntity> _repository;

    public EntityExistsQueryHandler(IRepository<TEntity> repository)
        => _repository = repository;

    public Task<bool> Handle(EntityExistsQuery<TEntity> request, CancellationToken ct)
        => _repository.AnyAsync(request.Predicate, ct);
}