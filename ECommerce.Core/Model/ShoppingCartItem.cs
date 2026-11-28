
using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class ShoppingCartItem : ModelBase
    {
        public int ShoppingCartId { get; set; } 
        public int OfferSrelId { get; set; }
        public int Quantity { get; set; } 
        public string? Action { get; set; } 

        public virtual ShoppingCart ShoppingCart { get; set; }
        public virtual OfferSrel OfferSrel { get; set; }
    }
}