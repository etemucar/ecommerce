using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class AttachmentModel
    {
        [JsonProperty("id")] 
        public string Id { get; set; }

        [JsonProperty("href", NullValueHandling = NullValueHandling.Ignore)]
        public string Href { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("mimeType", NullValueHandling = NullValueHandling.Ignore)]
        public string MimeType { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("@referredType")]
        public string ReferredType { get; set; } = "Attachment";        
    }
}

