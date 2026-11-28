using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferPrice : ModelBase
    {
        public int OrganizationId { get; set; }
        public string OfferPriceTypeCd { get; set; }  //ONETIME / DISCOUNT / ALLOWANCE
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? RunFrequency { get; set; }
        public string? RunFrequencyTypeCd { get; set; }
        public string CurrencyCode { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual ICollection<OfferPriceDetail> OfferPriceDetails { get; set; }
        public virtual ICollection<OfferOfferPriceRel> OfferOfferPriceRels { get; set; }
        public virtual ICollection<ShippingMethodOfferPriceRel> ShippingMethodOfferPriceRels { get; set; }
    }
}
