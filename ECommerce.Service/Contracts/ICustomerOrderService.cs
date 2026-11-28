using ECommerce.Core.Model;
using ECommerce.Core.Repository;

namespace ECommerce.Service.Contracts
{
    public interface ICustomerOrderService : IRepository<CustomerOrder>
    {
    }
}