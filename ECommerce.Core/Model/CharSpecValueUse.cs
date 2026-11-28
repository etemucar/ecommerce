using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CharSpecValueUse : ModelBase
    {

        public int CharSpecUseId { get; set; }
        public int CharSpecValueId { get; set; }
        public string? UseValue { get; set; }
        public int IsDefault { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual CharSpecUse CharSpecUse { get; set; }
        public virtual CharSpecValue CharSpecValue { get; set; }

    }

}

               
