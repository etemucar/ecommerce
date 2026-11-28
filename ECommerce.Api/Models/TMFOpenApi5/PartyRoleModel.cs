using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class PartyRoleModel : BaseModel
    {

        [JsonProperty("name")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [JsonProperty("role")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Role { get; set; }

        [JsonProperty("engagedParty")]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public PartyModel EngagedParty { get; set; }

        [JsonProperty("status")]
        [MaxLength(50)]
        public string Status { get; set; }

        [JsonProperty("validFor")]
        public TimePeriodModel ValidFor { get; set; }

        [JsonProperty("contactMedium")]
        public List<ContactMediumModel> ContactMedium { get; set; }
  
        public PartyRoleModel()
        {
            EngagedParty = new PartyModel();
            ValidFor = new TimePeriodModel();
            ContactMedium = new List<ContactMediumModel>();
        }

    }
}