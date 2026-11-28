using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class ShippingMethodOfferPriceRel : ModelBase
    {
        public int ShippingMethodId { get; set; } 
        public int OfferPriceId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual ShippingMethod ShippingMethod { get; set; }
        public virtual OfferPrice OfferPrice { get; set; }

    }
}
