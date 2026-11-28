using ECommerce.Api.Services;
using ECommerce.Core.Data;
using ECommerce.Core.Services;
using ECommerce.Data;
using ECommerce.Data.Services;
using ECommerce.Service.Contracts;
using ECommerce.Service.Implementations;

namespace ECommerce.Api.Extensions {
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ITokenService, TokenService>();            
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICloudinaryService, CloudinaryService>();

            services.AddScoped<IDigitalIdentityService, DigitalIdentityService>();
            services.AddScoped<IContactMediumService, ContactMediumService>();

            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IBusinessInterItemService, BusinessInterItemService>();
            services.AddScoped<IBusinessInterItemSpecService, BusinessInterItemSpecService>();
            services.AddScoped<IBusinessInterService, BusinessInterService>();
            services.AddScoped<IBusinessInterSpecService, BusinessInterSpecService>();
            services.AddScoped<ICharSpecService, CharSpecService>();
            services.AddScoped<ICharSpecUseService, CharSpecUseService>();
            services.AddScoped<ICharSpecValueService, CharSpecValueService>();
            services.AddScoped<ICharSpecValueUseService, CharSpecValueUseService>();
            services.AddScoped<IContentService, ContentService>();
            services.AddScoped<ICustomerOrderItemService, CustomerOrderItemService>();
            services.AddScoped<ICustomerOrderService, CustomerOrderService>();
            services.AddScoped<ICustomerOrderShipppingMethodRelService, CustomerOrderShipppingMethodRelService>();
            services.AddScoped<IIndividualService, IndividualService>();
            services.AddScoped<IInventoryStockService, InventoryStockService>();
            services.AddScoped<IItemPriceService, ItemPriceService>();
            services.AddScoped<ILanguageService, LanguageService>();
            services.AddScoped<ILocalizableFieldsService, LocalizableFieldsService>();
            services.AddScoped<ILocalizationService, LocalizationService>();
            services.AddScoped<IMediaAttachmentService, MediaAttachmentService>();
            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<IndividualService, IndividualService>();
            services.AddScoped<InventoryStockService, InventoryStockService>();
            services.AddScoped<IOfferCategoryService, OfferCategoryService>();
            services.AddScoped<IOfferOfferCategoryRelService, OfferOfferCategoryRelService>();
            services.AddScoped<IOfferOfferPriceRelService, OfferOfferPriceRelService>();
            services.AddScoped<IOfferPriceCategoryService, OfferPriceCategoryService>();
            services.AddScoped<IOfferPriceDetailService, OfferPriceDetailService>();
            services.AddScoped<IOfferPriceService, OfferPriceService>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IOfferSrelService, OfferSrelService>();
            services.AddScoped<IOrganizationLanguageRelService, OrganizationLanguageRelService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IPartyRoleAccountService, PartyRoleAccountService>();
            services.AddScoped<IPartyRoleService, PartyRoleService>();
            services.AddScoped<IPartyRoleTypePermissionRelService, PartyRoleTypePermissionRelService>();
            services.AddScoped<IPartyRoleTypeService, PartyRoleTypeService>();
            services.AddScoped<IPartyService, PartyService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IPlaceOfferRelService, PlaceOfferRelService>();
            services.AddScoped<IPlaceService, PlaceService>();
            services.AddScoped<IProductCatalogOfferRelService, ProductCatalogOfferRelService>();
            services.AddScoped<IProductCatalogService, ProductCatalogService>();
            services.AddScoped<IProductCategoryProductSpecRelService, ProductCategoryProductSpecRelService>();
            services.AddScoped<IProductCategoryService, ProductCategoryService>();
            services.AddScoped<IProductOfferingService, ProductOfferingService>();
            services.AddScoped<IProductSpecVolumeService, ProductSpecVolumeService>();
            services.AddScoped<IRelatedPartyService, RelatedPartyService>();
            services.AddScoped<ISalesChannelService, SalesChannelService>();
            services.AddScoped<IShippingMethodOfferPriceRelService, ShippingMethodOfferPriceRelService>();
            services.AddScoped<IShoppingCartItemService, ShoppingCartItemService>();
            services.AddScoped<IShoppingCartService, ShoppingCartService>();
            services.AddScoped<ItemPriceService, ItemPriceService>();

            return services;
        }
    }
}