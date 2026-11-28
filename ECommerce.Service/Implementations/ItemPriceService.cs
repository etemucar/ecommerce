using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Data;
using ECommerce.Data.Repositories;
using ECommerce.Service.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace ECommerce.Service.Implementations
{
    public class ItemPriceService : Repository<ItemPrice>, IItemPriceService
    {
        public ItemPriceService(ECommerceDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<IRepository<ItemPrice>> ilog) : base(context, httpContextAccessor,
            ilog)
        {
        }
    }
}