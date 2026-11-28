using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferPriceDetail : ModelBase
    {
        public int OfferPriceId { get; set; }
        public decimal Price { get; set; }
        public string PriceUnitTypeCd { get; set; }  // PARA / ORAN / FORMUL
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual OfferPrice OfferPrice { get; set; }

    }
}
