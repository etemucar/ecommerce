using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class MediaAttachment : ModelBase
    {
        
        public int MediaId { get; set; }
        public string EntityType { get; set; } //Product / Offer / Party
        public long EntityId { get; set; }
        public int Priority { get; set; }
        public int IsDefault { get; set; }
        public string? MetaData { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Media Media { get; set; }

    }

}

               
