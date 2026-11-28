
using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CustomerOrderShipppingMethodRel : ModelBase
    {
        public int CustomerOrderId { get; set; }
        public int ShippingMethodId { get; set; }

        public virtual CustomerOrder CustomerOrder { get; set; }
        public virtual ShippingMethod ShippingMethod { get; set; }
   }
}

