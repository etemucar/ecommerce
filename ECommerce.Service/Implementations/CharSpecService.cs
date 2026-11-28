using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Data;
using ECommerce.Data.Repositories;
using ECommerce.Service.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace ECommerce.Service.Implementations
{
    public class CharSpecService : Repository<CharSpec>, ICharSpecService
    {
        public CharSpecService(ECommerceDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<IRepository<CharSpec>> ilog) : base(context, httpContextAccessor,
            ilog)
        {
        }
    }
}