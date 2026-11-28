using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class Place : ModelBase
    {
        public int OrganizationId { get; set; }
        public int ParentId { get; set; }
        public string PlaceTypeCd { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual ICollection<PlaceOfferRel> PlaceOfferRels { get; set; }

    }
}
