using Microsoft.EntityFrameworkCore;
using ECommerce.Core.Model;
using ECommerce.Data.Seeding;


namespace ECommerce.Data
{
    public class ECommerceDbContext : DbContext
    { 
        public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
        {
        }


        public DbSet<AllSpecs> AllSpecs { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<BusinessInter> BusinessInter { get; set; }
        public DbSet<BusinessInterItem> BusinessInterItem { get; set; }
        public DbSet<BusinessInterType> BusinessInterType { get; set; }
        public DbSet<BusinessInterItemSpec> BusinessInterItemSpec { get; set; }
        public DbSet<BusinessInterSpec> BusinessInterSpec { get; set; }
        public DbSet<CharSpec> CharSpec { get; set; }
        public DbSet<CharSpecUse> CharSpecUse { get; set; }
        public DbSet<CharSpecValue> CharSpecValue { get; set; }
        public DbSet<CharSpecValueUse> CharSpecValueUse { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<ContactMedium> ContactMedium { get; set; }
        public DbSet<Content> Content { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<CustomerOrder> CustomerOrder { get; set; }
        public DbSet<CustomerOrderItem> CustomerOrderItem { get; set; }
        public DbSet<CustomerOrderShipppingMethodRel> CustomerOrderShipppingMethodRel { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<Individual> Individual { get; set; }
        public DbSet<Individual> InventoryStock { get; set; }
        public DbSet<ItemPrice> ItemPrice { get; set; }
        public DbSet<Language> Language { get; set; }
        public DbSet<Individual> Localization { get; set; }
        public DbSet<Individual> LocalizableFields { get; set; }
        public DbSet<Individual> Media { get; set; }
        public DbSet<MediaAttachment> MediaAttachment { get; set; }
        public DbSet<Neighborhood> Neighborhood { get; set; }
        public DbSet<Offer> Offer { get; set; }
        public DbSet<Offer> OfferCategory { get; set; }
        public DbSet<Offer> OfferOfferCategoryRel { get; set; }
        public DbSet<Offer> OfferSrel { get; set; }
        public DbSet<OfferPriceCategory> OfferPriceCategory { get; set; }
        public DbSet<OfferPriceDetail> OfferPriceDetail { get; set; }
        public DbSet<OfferOfferPriceRel> OfferOfferPriceRel { get; set; }
        public DbSet<OfferPrice> OfferPrice { get; set; }
        public DbSet<Organization> Organization { get; set; }
        public DbSet<OrganizationLanguageRel> OrganizationLanguageRel { get; set; }
        public DbSet<Party> Party { get; set; }
        public DbSet<PartyRoleAccount> PartyRoleAccount { get; set; }
        public DbSet<PartyRole> PartyRole { get; set; }
        public DbSet<PartyRole> PartyRoleType { get; set; }
        public DbSet<PartyRoleTypePermissionRel> PartyRoleTypePermissionRel { get; set; }
        public DbSet<Permission> Permission { get; set; }
        public DbSet<Place> Place { get; set; }
        public DbSet<PlaceOfferRel> PlaceOfferRel { get; set; }
        public DbSet<ProductCatalog> ProductCatalog { get; set; }
        public DbSet<ProductCatalogOfferRel> ProductCatalogOfferRel { get; set; }
        public DbSet<ProductCategory> ProductCategory { get; set; }
        public DbSet<ProductCategoryProductSpecRel> ProductCategoryProductSpecRel { get; set; }
        public DbSet<ProductSpec> ProductSpec { get; set; }
        public DbSet<ProductSpecVolume> ProductSpecVolume { get; set; }        
        public DbSet<ProductOffering> ProductOffering { get; set; }
        public DbSet<RelatedParty> RelatedParty { get; set; }        
        public DbSet<SalesChannel> SalesChannel { get; set; }
        public DbSet<ShippingMethod> ShippingMethod { get; set; }
        public DbSet<ShippingMethodOfferPriceRel> ShippingMethodOfferPriceRel { get; set; }
        public DbSet<ShoppingCart> ShoppingCart { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItem { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<Town> Town { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.HasDefaultSchema("DTEUCAR");
            //RelationalModelBuilderExtensions.HasMaxIdentifierLength(modelBuilder, 30) Method
            //modelBuilder.Model.Relational().MaxIdentifierLength = 30;
            DataSeed.Seed(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ECommerceDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}