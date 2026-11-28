using ECommerce.Core.Model;
using ECommerce.Core.Repository;

namespace ECommerce.Service.Contracts
{
    public interface IShoppingCartItemService : IRepository<ShoppingCartItem>
    {
    }
}