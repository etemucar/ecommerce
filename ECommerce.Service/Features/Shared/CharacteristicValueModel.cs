// Service/Dto/Request/CharacteristicValueCreateRequest.cs
using ECommerce.Core.Base;

namespace ECommerce.Service.Features.Shared
{
    public class CharacteristicValueModel : DtoBase
    {

        public int IsDefault { get; set; } = 0;
        public string Value { get; set; }
        public string? ValueType { get; set; }
        public string? UnitOfMeasure { get; set; }
        public object? ValueFrom { get; set; }
        public object? ValueTo { get; set; }
        public TimePeriodModel ValidFor { get; set; }
        
    }
}