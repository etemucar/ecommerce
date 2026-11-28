using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class ProductModel
    {

        public int ProductId { get; set; }
        public int ProductSpecId { get; set; }
        public string ProductSpecCd { get; set; }
        public string ProductSpecName { get; set; }
        public string ProductSpecDescription { get; set; }
        public string ProductSpecTypeCd { get; set; }
        public string ProductStockCode { get; set; }
        public int ProductCategoryId { get; set; }
        public string ProductCategoryCd { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductCategoryDescription { get; set; }
        public int CampaignOfferId { get; set; }
        public string CampaignOfferCd { get; set; }
        public string CampaignOfferTypeCd { get; set; }
        public string CampaignOfferDescription { get; set; }
        public DateOnly CampaignValidFrom { get; set; }   
        public DateOnly CampaignValidThru { get; set; }   
        public int ProductOfferId { get; set; }
        public string ProductOfferCd { get; set; }
        public string ProductOfferDescription { get; set; }
        public string ProductContentText { get; set; }

        public IList<OfferPriceModel> OfferPrices { get; set; }
        public IList<MediaDto> Medias { get; set; }
        public IList<ProductSpecVolumeDto> ProductSpecVolumes { get; set; }
        public IList<PlaceOfferRelModel> PlaceOfferRelModels { get; set; }

        public ProductModel()
        {
            OfferPrices = new List<OfferPriceModel>();
            Medias = new List<MediaDto>();
            ProductSpecVolumes = new List<ProductSpecVolumeDto>();
            PlaceOfferRelModels = new List<PlaceOfferRelModel>();
        }
    }
}