using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class ItemPrice : ModelBase 
    {
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public int OfferPriceId { get; set; }
        public string OfferPriceTypeCd { get; set; }  //ONETIME / DISCOUNT / ALLOWANCE
        public decimal Price { get; set; }  
        public string CurrencyCode { get; set; }

   }
}