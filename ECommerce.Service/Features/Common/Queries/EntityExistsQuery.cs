using System.Linq.Expressions;
using ECommerce.Core.Base;
using MediatR;


namespace ECommerce.Service.Features.Common.Queries;
public record EntityExistsQuery<TEntity>(
    Expression<Func<TEntity, bool>> Predicate
) : IRequest<bool> 
  where TEntity : ModelBase;