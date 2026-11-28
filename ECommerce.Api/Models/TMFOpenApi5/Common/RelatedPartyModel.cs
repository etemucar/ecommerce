using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5.Common
{
    public class PartyOrPartyRoleModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("href", NullValueHandling = NullValueHandling.Ignore)]
        public string Href { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("@type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; } = "RelatedParty";

        [JsonProperty("@referredType", NullValueHandling = NullValueHandling.Ignore)]
        public string ReferredType { get; set; }
    }

    public class RelatedPartyModel
    {
        [JsonProperty("role", Required = Required.Always)]
        public string Role { get; set; } // "Owner", "Creator" vs.

        [JsonProperty("@type")]
        public string Type { get; set; } = "RelatedPartyRefOrPartyRoleRef"; // Discriminator

        [JsonProperty("partyOrPartyRole")]
        public PartyOrPartyRoleModel PartyOrPartyRole { get; set; } = new();
    }    
}