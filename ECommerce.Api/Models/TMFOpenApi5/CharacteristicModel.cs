using ECommerce.Api.Models.TMFOpenApi5.Common;
using Newtonsoft.Json;

namespace ECommerce.Api.Models.TMFOpenApi5
{

    public class CharacteristicRelationshipModel : BaseModel
    {
        [JsonProperty("parentSpecificationId")]
        public string ParentSpecificationId { get; set; }

        [JsonProperty("parentSpecificationHref")]
        public string ParentSpecificationHref { get; set; }

        [JsonProperty("characteristicSpecificationId")]
        public string CharacteristicSpecificationId { get; set; }

        [JsonProperty("relationshipType")]
        public string RelationshipType { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = null!;        

        [JsonProperty("validFor")]
        public TimePeriodModel ValidFor { get; set; }        
    }

    public class CharacteristicModel : BaseModel
    {

        [JsonProperty("name")]
        public string Name { get; set; } = null!;

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("valueType")]
        public string ValueType { get; set; } = "string";

        [JsonProperty("configurable")]
        public int Configurable { get; set; } = 0;

        [JsonProperty("minCardinality")]
        public int MinCardinality { get; set; } = 0;

        [JsonProperty("maxCardinality")]
        public int MaxCardinality { get; set; } = 1;

        [JsonProperty("isUnique")]
        public int IsUnique { get; set; } = 0;

    }

    public class CharacteristicValueModel : BaseModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("valueType")]
        public string ValueType { get; set; }

        [JsonProperty("unitOfMeasure")]
        public string? UnitOfMeasure { get; set; } // "Mbps", "GB", "adet"
        
        [JsonProperty("valueFrom")]
        public string? ValueFrom { get; set; }

        [JsonProperty("valueTo")]
        public string? ValueTo { get; set; }

        [JsonProperty("isDefault")]
        public int IsDefault { get; set; } = 0;

        public TimePeriodModel ValidFor { get; set; }
    }

    public class ProductSpecCharacteristicModel : CharacteristicModel
    {
        [JsonProperty("charSpecRelationship")]
        public List<CharacteristicRelationshipModel> CharSpecRelationship { get; set; } = new();

        [JsonProperty("characteristicValueSpecification")]
        public List<CharacteristicValueModel> CharacteristicValueSpecification { get; set; } = new();
        
    }

}