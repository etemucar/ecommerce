// Service/Dto/Request/RelatedPartyCreateRequest.cs
using Newtonsoft.Json;

namespace ECommerce.Service.Dto.Shared
{
    public class PartyOrPartyRoleDto
    {
        [JsonProperty("id")]
        public string Id { get; set; } // "1234"

        [JsonProperty("@type")]
        public string Type { get; set; } = "PartyRef"; // "PartyRef" veya "PartyRoleRef"

        [JsonProperty("@referredType")]
        public string ReferredType { get; set; } = "Individual"; // "Individual", "Organization"
    }

    public class RelatedPartyDto
    {
        [JsonProperty("role", Required = Required.Always)]
        public string Role { get; set; } // "Owner", "Creator" vs.

        [JsonProperty("@type")]
        public string Type { get; set; } = "RelatedPartyRefOrPartyRoleRef"; // Discriminator

        [JsonProperty("partyOrPartyRole")]
        public PartyOrPartyRoleDto PartyOrPartyRole { get; set; } = new();
    }
}