using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Data;
using ECommerce.Data.Repositories;
using ECommerce.Service.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace ECommerce.Service.Implementations
{
    public class PartyService : Repository<Party>, IPartyService
    {
        public PartyService(ECommerceDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<IRepository<Party>> ilog) : base(context, httpContextAccessor,
            ilog)
        {
        }
    }
}