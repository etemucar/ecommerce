using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class OfferSrel : ModelBase
    {
        public int OfferFromId { get; set; }
        public int OfferToId { get; set; }
        public string OfferSrelTypeCd { get; set; }  //ICERIR, IKAME, MUADILIDIR, ONERIR
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Offer OfferFrom { get; set; }
        public virtual Offer OfferTo { get; set; }
        public virtual ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }

    }    
}
