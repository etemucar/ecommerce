using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class SalesChannel : ModelBase
    {
        public int OrganizationId { get; set; } 
        public int ParentId { get; set; }
        public string SalesChannelCd { get; set; } 
        public string SalesChannelTypeCd { get; set; } //Store, Web, Mobil
        public string Name { get; set; }
        public string? Description { get; set; }

        public virtual Organization Organization { get; set; }

    }
}
