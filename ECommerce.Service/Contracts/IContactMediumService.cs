using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Service.Dto.Shared;

namespace ECommerce.Service.Contracts
{
    public interface IContactMediumService: IRepository<ContactMedium>
    {
        // Mevcut metodların (AddAsync, UpdateAsync vs.) yanına şunu ekle:
        Task UpsertContactMediumAsync(int partyId, ContactMediumDto medium, bool isFromCredential = false);
    }
}