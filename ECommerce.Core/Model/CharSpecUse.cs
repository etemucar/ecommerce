using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CharSpecUse : ModelBase
    {
        public int CharSpecId { get; set; }
        public string CharSpecUseCd { get; set; }
        public string EntityType { get; set; } //Product / Offer / Party
        public int EntityId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual CharSpec CharSpec { get; set; }
        public virtual ICollection<CharSpecValueUse> CharSpecValueUses { get; set; }

    }

}

               
