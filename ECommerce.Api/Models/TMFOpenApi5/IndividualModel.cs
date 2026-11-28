using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using ECommerce.Service.Dto;
using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class IndividualModel : BaseModel
    {

        [JsonProperty("givenName")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string GivenName { get; set; }

        [JsonProperty("familyName")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string FamilyName { get; set; }

        public IndividualModel()
        {
        }
       
        public IndividualModel(IndividualDto entityDto)
        {
            GivenName = entityDto.Name;
            FamilyName = entityDto.LastName;
        }

        public IndividualDto CopyToIndividualDto(PartyDto partyDto)
        {
            IndividualDto entityDto = new IndividualDto();
            entityDto.PartyId = partyDto.Id;
            entityDto.Name = GivenName;
            entityDto.LastName = FamilyName;
            return entityDto;
        }    
        
    }
}