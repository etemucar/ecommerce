using ECommerce.Core.Base;

namespace ECommerce.Core.Model {

    public class ProductOffering : ModelBase
    {
        public int OfferId { get; set; }
        public string Name { get; set; }
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public string Type { get; set; }

        public virtual Offer Offer { get; set; }

    }
}
