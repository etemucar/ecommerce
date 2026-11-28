using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class ProductOfferingModel : BaseModel
    {
        // TM Forum standardına uygun, API kaynağını belirtir
        [JsonProperty("href")]
        public string? Href { get; set; }

        [JsonProperty("id")]
        [Required]
        public string OfferSrelId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("@type")] 
        public string? Type { get; set; }
    }

}