using System.Collections.Generic;
using ECommerce.Core.Base;

namespace ECommerce.Service.Features.Shared
{
    public class CharacteristicModel : DtoBase
    {
        public string Name { get; set; } // örneğin: "Port Sayısı", "Bant Genişliği", "Renk"

        public string? Description { get; set; }

        public string ValueType { get; set; } = "string"; // string, number, boolean, array

        public int Configurable { get; set; } = 0;

        public int MinCardinality { get; set; } = 0;

        public int MaxCardinality { get; set; } = 1;

        public bool IsUnique { get; set; } = false;

        public List<CharacteristicRelationshipModel> CharSpecRelationship { get; set; } = new();

        public List<CharacteristicValueModel> CharacteristicValueSpecification { get; set; } = new();
    }
}