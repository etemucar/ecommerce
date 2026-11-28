using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class Content : ModelBase
    {
        
        public string EntityType { get; set; } //Product / Offer / Party
        public int EntityId { get; set; }
        public string ContentType { get; set; } //Content / HoeToUse
        public string Text { get; set; } //Product / Offer / Party
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }
        public string LanguageCd { get; set; }

    }

}

               
