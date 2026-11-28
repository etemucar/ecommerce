using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CharSpecValue : ModelBase
    {

        public long CharSpecId { get; set; }
        public int IsDefault { get; set; } = 0;
        public string Value { get; set; } // string, int, bool, double vs. olabilir → object
        public string? ValueType { get; set; } // "string", "number", "boolean"
        public string? UnitOfMeasure { get; set; } // "Mbps", "GB", "adet"
        public object? ValueFrom { get; set; } // range için (örneğin min)
        public object? ValueTo { get; set; } // range için (örneğin max)
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }
        
        public virtual CharSpec CharSpec { get; set; }
        public virtual ICollection<CharSpecValueUse> CharSpecValueUses { get; set; }

    }

}



               
