using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferCategory : ModelBase
    {
        public int OrganizationId { get; set; }
        public int ParentId { get; set; }
        public string OfferCategoryCd { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
 
        public virtual Organization Organization { get; set; }


         public virtual ICollection<OfferOfferCategoryRel> OfferOfferCategoryRels { get; set; }

    }
}
