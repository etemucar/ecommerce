using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class DigitalIdentityModel : BaseModel
    {
        [JsonProperty("nickname")]
        [MaxLength(100)]
        public string Nickname { get; set; }

        [JsonProperty("attachment")]
        public List<AttachmentModel> attachment { get; set; }

        [JsonProperty("contactMedium")]
        public List<ContactMediumModel> ContactMedium { get; set; }

        [JsonProperty("credential")]
        [Required(ErrorMessage = "credential alanı zorunludur")]
        public List<CredentialModel> Credential { get; set; }

        [JsonProperty("individualIdentified")]
        [Required(ErrorMessage = "individualIdentified alanı zorunludur")]
        public RelatedPartyModel IndividualIdentified { get; set; }

        [JsonProperty("partyRoleIdentified")]
        [Required(ErrorMessage = "partyRoleIdentified alanı zorunludur")]
        public List<RelatedPartyModel> PartyRoleIdentified { get; set; }

        [JsonProperty("relatedParty")]
        [Required(ErrorMessage = "partyRoleIdentified alanı zorunludur")]
        public List<RelatedPartyModel> RelatedParty { get; set; }

        [JsonProperty("validFor")]
        public TimePeriodModel ValidFor { get; set; }

        public DigitalIdentityModel()
        {
            ContactMedium = new List<ContactMediumModel>();
            Credential = new List<CredentialModel>();
            ValidFor = new TimePeriodModel();
            IndividualIdentified = new RelatedPartyModel {  PartyOrPartyRole = new PartyOrPartyRoleModel {ReferredType = "Individual"}  };
            PartyRoleIdentified = new List<RelatedPartyModel>();
        }
    }

    public class DigitalIdentityResponseModel : BaseModel
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("href")]
        public string Href => $"/digitalIdentity/{Id}";

        [JsonProperty("status")]
        public string Status { get; set; } = "created";

        [JsonProperty("creationDate")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("description")]
        public string Description { get; set; } = "Digital identity created successfully";

    }

    public class CredentialModel : BaseModel
    {
        [JsonProperty("id")]
        [MaxLength(50)]
        public string Id { get; set; }

        [JsonProperty("login")]
        [MaxLength(255)]
        [Required(ErrorMessage = "login zorunludur")]
        public string Login { get; set; }

        [JsonProperty("password")]
        [Required(ErrorMessage = "password zorunludur")]
        public string Password { get; set; }

        [JsonProperty("state")]
        [MaxLength(20)]
        public string State { get; set; } = "pending";

        [JsonProperty("trustLevel")]
        [MaxLength(20)]
        public string TrustLevel { get; set; } = "low";

        [JsonProperty("contactMedium")]
        public List<ContactMediumModel> ContactMedium { get; set; }

        public CredentialModel()
        {
            ContactMedium = new List<ContactMediumModel>();
        }
    }
}