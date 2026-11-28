using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferOfferCategoryRel : ModelBase
    {
        public int OfferId { get; set; }
        public int OfferCategoryId { get; set; }
        public int PrimaryFlag { get; set; }

        public virtual Offer Offer { get; set; }
        public virtual OfferCategory OfferCategory { get; set; }
    }
}
