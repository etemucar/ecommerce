using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class OfferPriceCategory : ModelBase
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string OfferPriceCategoryCd { get; set; }

    }
}