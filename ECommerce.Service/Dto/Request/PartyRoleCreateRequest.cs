using ECommerce.Core.Base;
using ECommerce.Service.Dto.Shared;

namespace ECommerce.Service.Dto.Request
{
    public class CreatePartyRoleRequest : DtoBase
    {
        public string Role { get; set; } = null!;
        public RelatedPartyDto EngagedParty { get; set; } = null!;
        public List<ContactMediumCreateRequest> ContactMedium { get; set; } = new();
    }
}