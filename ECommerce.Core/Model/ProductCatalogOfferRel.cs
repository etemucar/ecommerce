using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class ProductCatalogOfferRel : ModelBase
    {
        public int ProductCatalogId { get; set; }
        public int OfferId { get; set; }
        public int Priority { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual ProductCatalog ProductCatalog { get; set; }
        public virtual Offer Offer { get; set; }

    }

}

               
