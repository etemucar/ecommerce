using System.Threading.Tasks;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Service.Dto;
using ECommerce.Service.Dto.Request;
using ECommerce.Service.Dto.Response;

namespace ECommerce.Service.Contracts
{
    public interface IPartyRoleTypeService : IRepository<PartyRoleType>
    {
    }
}