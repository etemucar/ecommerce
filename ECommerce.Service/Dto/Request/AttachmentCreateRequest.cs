using ECommerce.Core.Base;
using Newtonsoft.Json;

namespace ECommerce.Service.Dto.Request
{
    public class AttachmentCreateRequest : DtoBase
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("mimeType")]
        public string MimeType { get; set; } // örneğin "image/jpeg", "application/pdf"

        [JsonProperty("url")]
        public string Url { get; set; } // dosyanın gerçek konumu (S3, CDN, vs.)

        [JsonProperty("@referredType")]
        public string ReferredType { get; set; } = "Attachment";
    }
}