using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5.Common
{
    public class QuantityModel
    {
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 1;

        [JsonProperty("units")]
        public string Units { get; set; } = "pieces";
    }
}