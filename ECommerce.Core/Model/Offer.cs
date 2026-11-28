using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class Offer : ModelBase
    {
        public int OrganizationId { get; set; }
        public string OfferCd { get; set; }
        public string? Description { get; set; }
        public string OfferTypeCd { get; set; } //SIMPLE, BUNDLE
        public int? ProductSpecId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual ProductSpec ProductSpec { get; set; }
        public virtual ICollection<OfferSrel> OfferDetailsFrom { get; set; }
        public virtual ICollection<OfferSrel> OfferDetailsTo { get; set; }
        public virtual ICollection<OfferOfferCategoryRel> OfferOfferCategoryRels { get; set; }
        public virtual ICollection<OfferOfferPriceRel> OfferOfferPriceRelFroms { get; set; }
        public virtual ICollection<OfferOfferPriceRel> OfferOfferPriceRelToes { get; set; }
        public virtual ICollection<ProductCatalogOfferRel> ProductCatalogOfferRels { get; set; }
        public virtual ICollection<PlaceOfferRel> PlaceOfferRels { get; set; }
        public virtual ICollection<ProductOffering>? ProductOfferings { get; set; }


    }
    
}

               
