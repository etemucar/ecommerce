
using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class InventoryStock : ModelBase
    {
        public int ProductSpecId { get; set; }
        public int Quantity { get; set; }
        public int QuantityLowLevel { get; set; }
 
        public virtual ProductSpec ProductSpec { get; set; }
    }
}