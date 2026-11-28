using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CharSpec : ModelBase
    {
        public int OrganizationId { get; set; }
        public string CharSpecCd { get; set; }
        public string CharSpecCategoryCd { get; set; } //ProductSpec / Offer / Party / Stock
        public string CharSpecDataTypeCd { get; set; } //string / number / enum / bool / range
        public string CharSpecTypeCd { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Configurable { get; set; } = 0;
        public int MinCardinality { get; set; }
        public int MaxCardinality { get; set; }
        public int IsUnique { get; set; } = 0;

        public virtual Organization Organization { get; set; }
        public virtual ICollection<CharSpecValue> CharSpecValues { get; set; }
        public virtual ICollection<CharSpecUse> CharSpecUses { get; set; }

    }

}

               
