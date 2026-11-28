
using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class ShoppingCart : ModelBase
    {
        public int OrganizationId { get; set; }
        public int PartyId { get; set; }
        public int PartyRoleId { get; set; }
        public DateOnly ShoppingCartExpiresDate { get; set; }
        public DateOnly LastUpdateDate { get; set; }


        public virtual Organization Organization { get; set; }
        public virtual ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }

    }
}