using System.ComponentModel.DataAnnotations;
using ECommerce.Service.Dto;
using Newtonsoft.Json;

namespace ECommerce.Api.Models
{
    public class PartyModel
    {
        [JsonProperty("@type")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Type { get; set; }

        [JsonProperty("href")]
        [MaxLength(250)]
        public string? Href { get; set; }

        [JsonProperty("id")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PartyId { get; set; }

        [JsonProperty("name")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [JsonProperty("@referredType")]
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ReferredType { get; set; }

        public PartyModel()
        {
        }
    }
}