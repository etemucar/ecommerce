using ECommerce.Core.Base;

namespace ECommerce.Service.Features.Shared
{
    public class CharacteristicRelationshipModel : DtoBase
    {
        public string ParentSpecificationId { get; set; }

        public string CharacteristicSpecificationId { get; set; }

        public string RelationshipType { get; set; }

        public TimePeriodModel ValidFor { get; set; }
        
    }
}