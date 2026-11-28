using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferOfferPriceRel : ModelBase
    {
        public int OfferFromId { get; set; }
        public int OfferToId { get; set; }
        public int OfferPriceId { get; set; }
        public string? OfferPriceCategoryCd { get; set; }
        public int Priority { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Offer OfferFrom { get; set; }
        public virtual Offer OfferTo { get; set; }
        public virtual OfferPrice OfferPrice { get; set; }

    }
}
