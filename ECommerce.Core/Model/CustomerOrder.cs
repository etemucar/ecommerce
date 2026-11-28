
using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class CustomerOrder : ModelBase
    {
        public int PartyId { get; set; }
        public int PartyRoleId { get; set; }
        public int BusinessInterId { get; set; }
        public int QuoteId { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SubTotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public string CurrencyCode { get; set; }
        public string PaymentMethodId { get; set; }  //CREDIT_CARD / TRANSFER / HOME_COLLECT
        public int PaymentStatusId { get; set; } // DRAFT / PENDING_PAYMENT / PAID, PROCESSING
        public int ShippingMethodId { get; set; }
        public int ShippingAddressId { get; set; }
        public int BillingAddressId { get; set; }
        public DateOnly? ExpectedDeliveryDate { get; set; }
        public DateOnly? ActualDeliveryDate { get; set; }
        public int SaleChannelId { get; set; }

        public virtual Party Party { get; set; }
        public virtual PartyRole PartyRole { get; set; }
        public virtual BusinessInter BusinessInter { get; set; }
        public virtual ICollection<CustomerOrderItem> CustomerOrderItems { get; set; }
        public virtual ICollection<CustomerOrderShipppingMethodRel> CustomerOrderShipppingMethodRels { get; set; }
   }
}

