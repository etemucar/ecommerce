using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class PartyRoleAccount : ModelBase
    {
        public int PartyRoleId { get; set; }
        public string CurrencyCode { get; set; }

        public virtual PartyRole PartyRole { get; set; }

    }
}