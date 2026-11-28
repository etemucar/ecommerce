using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class Organization : ModelBase
    {
        public int PartyId { get; set; }
        public string Name { get; set; }
        public string? TaxOffice { get; set; }
        public long TaxNumber { get; set; }
        public long IdentityNumber { get; set; }
        public string? TradeName { get; set; }
        public long TradeRegisterNumber { get; set; }
        public long MersisNo { get; set; }

        public virtual Party Party { get; set; }
        public virtual ICollection<PartyRole> PartyRoles { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; }
        public virtual ICollection<Offer> Offers { get; set; }
        public virtual ICollection<OfferCategory> OfferCategories { get; set; }
        public virtual ICollection<OfferPrice> OfferPrices { get; set; }
        public virtual ICollection<SalesChannel> SalesChannels { get; set; }
        public virtual ICollection<ProductCatalog> ProductCatalogs { get; set; }
        public virtual ICollection<CharSpec> CharSpecs { get; set; }
        public virtual ICollection<ProductCategory> ProductCategories { get; set; }
        public virtual ICollection<ProductSpec> ProductSpecs { get; set; }
        public virtual ICollection<OrganizationLanguageRel> OrganizationLanguageRels { get; set; }
        public virtual ICollection<Place> Places { get; set; }
        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; }
        public virtual ICollection<BusinessInter> BusinessInters { get; set; }
        public virtual ICollection<ShippingMethod> ShippingMethods { get; set; }
    }
}
