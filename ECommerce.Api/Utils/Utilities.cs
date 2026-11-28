using System.Security.Cryptography;
using System.Numerics;
using System.Reflection;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ECommerce.Api.Utils
{
    public static class Utilities
    {

        /// <summary>
        ///     PopCount helper to compute Hamming distance between two 64‑bit hashes.
        /// </summary>
        public static int HammingDistance(ulong a, ulong b) => BitOperations.PopCount(a ^ b);

        public static void CreateOrganizationShop(ILocalizationService _localizationService, ILocalizableFieldsService _localizableFieldsService, IProductCatalogService _productCatalogService, IOfferService _offerService, int organizationId, string lang)
        {
            ProductCatalogDto productCatalogDto = new ProductCatalogDto();
            productCatalogDto.OrganizationId = organizationId;
            productCatalogDto.ProductCatalogCd = "Magaza";
            productCatalogDto.Name = "Mağaza";
            productCatalogDto.Description = "Varsayılan mağaza kataloğu. Tüm ürünleri tutar";
            productCatalogDto.ValidFrom = DateOnly.MinValue;
            productCatalogDto.ValidThru = DateOnly.MaxValue;
            productCatalogDto.Id = _productCatalogService.Add(productCatalogDto.ToEntity());
            AddLocalizationValue(_localizationService, _localizableFieldsService, productCatalogDto.ToEntity(), lang);
            productCatalogDto = new ProductCatalogDto();
            productCatalogDto.OrganizationId = organizationId;
            productCatalogDto.ProductCatalogCd = "Vitrin";
            productCatalogDto.Name = "Vitrin";
            productCatalogDto.Description = "Ana sayfada gösterilecek ürünleri tutar";
            productCatalogDto.ValidFrom = DateOnly.MinValue;
            productCatalogDto.ValidThru = DateOnly.MaxValue;
            productCatalogDto.Id = _productCatalogService.Add(productCatalogDto.ToEntity());
            AddLocalizationValue(_localizationService, _localizableFieldsService, productCatalogDto.ToEntity(), lang);
            OfferDto offerDto = new OfferDto();
            offerDto.OrganizationId = organizationId;
            offerDto.OfferCd = "KMP";
            offerDto.OfferTypeCd = "SIMPLE";
            offerDto.Description = "Baz kampanya";
            offerDto.ValidFrom = DateOnly.MinValue;
            offerDto.ValidThru = DateOnly.MaxValue;
            offerDto.Id = _offerService.Add(offerDto.ToEntity());
            AddLocalizationValue(_localizationService, _localizableFieldsService, offerDto.ToEntity(), lang);
        }

        public static void AddLanguageToOrganization(IOrganizationLanguageRelService _organizationLanguageRelService, int organizationId, string lang)
        {
            OrganizationLanguageRelDto organizationLanguageRelDto = new OrganizationLanguageRelDto();
            organizationLanguageRelDto.OrganizationId = organizationId;
            organizationLanguageRelDto.LanguageCd = lang;
            _organizationLanguageRelService.Add(organizationLanguageRelDto.ToEntity());
        }

        public static void AddLocalizationValue<T>(ILocalizationService _localizationService, ILocalizableFieldsService _localizableFieldsService, T entity, string lang)
        {
            string entityType = entity.GetType().Name;
            var fields = _localizableFieldsService.Find(x => x.EntityType == entityType);
            foreach (var field in fields)
            {
                PropertyInfo propInfo = entity.GetType().GetProperty(field.EntityField); //this returns null
                var propValue = propInfo.GetValue(entity, null);
                if (propValue != null)
                {
                    if (propValue.ToString() != "")
                    {
                        LocalizationDto localizationDto = new LocalizationDto();
                        localizationDto.EntityType = entityType;
                        localizationDto.EntityField = field.EntityField;
                        localizationDto.Value = propValue.ToString();
                        localizationDto.LanguageCd = lang;
                        propInfo = entity.GetType().GetProperty("Id"); //this returns null
                        propValue = propInfo.GetValue(entity, null);
                        localizationDto.EntityId = (Int32)propValue;
                        _localizationService.Add(localizationDto.ToEntity());
                    }
                }
            }
        }

        public static string GetStateFromStatusId(int statusId)
        {
            return "ACTIVE";
        }

        public static int GetStatusIdFromState(string state)
        {
            return 1;
        }

        public static string GetHref()
        {
            return "";
        }
    }   
}