using ECommerce.Core.Base;
using ECommerce.Service.Dto.Shared;
using Newtonsoft.Json;

namespace ECommerce.Service.Dto.Request
{
    public class DigitalIdentityCreateRequest : DtoBase
    {
        public RelatedPartyDto IndividualIdentified { get; set; } = null!;

        public RelatedPartyDto PartyRoleIdentified { get; set; } = null!;

        public List<AttachmentCreateRequest> Attachment { get; set; } = new();

        public List<RelatedPartyDto> RelatedParty { get; set; } = new();

        public List<CredentialDto> Credential { get; set; } = new();

        public List<ContactMediumDto> ContactMedium { get; set; } = new();
    }
}