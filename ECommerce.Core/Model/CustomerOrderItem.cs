
using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CustomerOrderItem : ModelBase
    {
        public int CustomerOrderId { get; set; }
        public int OfferFromId { get; set; }
        public int OfferToId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ItemPrice { get; set; } // ((UnitPrice - DiscountAmount) - TaxAmount) * Quantity
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Weight { get; set; }
        public decimal Dimensions { get; set; }
        public int? ReturnedQuantity { get; set; }
        public string? ReturnReason { get; set; }
        public int? ReturnStatusId { get; set; } 


        public virtual CustomerOrder CustomerOrder { get; set; }
        public virtual Offer OfferFrom { get; set; }
        public virtual Offer OfferTo { get; set; }
   }
}

