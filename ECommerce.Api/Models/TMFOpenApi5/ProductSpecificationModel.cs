using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ECommerce.Api.Models.TMFOpenApi5.Common;

namespace ECommerce.Api.Models.TMFOpenApi5
{
    public class ProductSpecificationCreateModel : BaseModel
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }

        [JsonProperty("productNumber")]
        public string ProductNumber { get; set; }

        [JsonProperty("isBundle")]
        public bool IsBundle { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; } = "1.0";

        [JsonProperty("lifecycleStatus")]
        public string LifecycleStatus { get; set; } = "Active";

        [JsonProperty("validFor")]
        public TimePeriodModel ValidFor { get; set; }

        [JsonProperty("bundledProductSpecification")]
        public List<BundledProductSpecificationRefModel> BundledProductSpecification { get; set; }

        [JsonProperty("productSpecCharacteristic")]
        public List<ProductSpecCharacteristicModel> ProductSpecCharacteristic { get; set; }

        [JsonProperty("attachment")]
        public List<AttachmentModel> Attachment { get; set; }

        [JsonProperty("relatedParty")]
        public List<RelatedPartyModel> RelatedParty { get; set; }

    }

    public class ProductSpecificationModel : ProductSpecificationCreateModel
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("href")] public string Href { get; set; }
        [JsonProperty("lastUpdate")] public DateTime? LastUpdate { get; set; }

    }

    public class BundledProductSpecificationRefModel
    {
        [JsonProperty("id")] public string Id { get; set; }
        [JsonProperty("href")] public string Href { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("lifecycleStatus")] public string LifecycleStatus { get; set; } = "Active";
        [JsonProperty("@referredType")] public string ReferredType { get; set; } = "ProductSpecification";
    }

}