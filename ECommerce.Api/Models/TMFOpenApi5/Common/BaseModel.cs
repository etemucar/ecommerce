using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5.Common
{
    public abstract class BaseModel
    {
        [JsonProperty("@baseType", NullValueHandling = NullValueHandling.Ignore)]
        public string BaseType { get; set; }

        [JsonProperty("@type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        [JsonProperty("@schemaLocation", NullValueHandling = NullValueHandling.Ignore)]
        public string SchemaLocation { get; set; }
    }
}
