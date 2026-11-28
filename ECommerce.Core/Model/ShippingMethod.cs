using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class ShippingMethod : ModelBase
    {
        public int OrganizationId { get; set; }
        public int CarrierPartyId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int DeliverySpeedHours { get; set; }
        public string ShippingMethodCategory { get; set; } //SPEED / LOCATION / CARRIER / PAYMENT

        public virtual Organization Organization { get; set; }
        public virtual Party CarrierParty { get; set; }

        public virtual ICollection<CustomerOrderShipppingMethodRel> CustomerOrderShipppingMethodRels { get; set; }
        public virtual ICollection<ShippingMethodOfferPriceRel> ShippingMethodOfferPriceRels { get; set; }
        //STANDARD / EXPRESS / NEXT_DAY / SAME_DAY / APPOINTMENT
        //HOME_DELIVERY / BRANCH_PICKUP / STORE_PICKUP / LOCKER_PICKUP / 
        //ARAS_CARGO / MNG_CARGO / YURTICI_CARGO / PTT_CARGO / TRENDYOL_EXPRESS / HEPSIJET
        //FREE_SHIPPING / FIXED_RATE / CASH_ON_DELIVERY / CONDITIONAL_FREE
        //COLD_CHAIN / FRAGILE / OVERSIZED / INTERNATIONAL
    }
}

