using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Controllers;
using ECommerce.Api.Models.TMFOpenApi5;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using ECommerce.Api.Utils;
using Newtonsoft.Json;

namespace ECommerce.Api.Models
{
    public class ShoppingCartItemModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("href")]
        public string? Href { get; set; }

        [Required]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("action")]
        public string? Action { get; set; }

        [JsonProperty("relatedProductOffering")]
        public ProductOfferingModel productOffering { get; set; }

        [JsonProperty("itemPrice")]
        public ItemPriceModel ItemPriceModel { get; set; }

        public ShoppingCartItemModel()
        {
            productOffering = new ProductOfferingModel();
            ItemPriceModel = new ItemPriceModel();
        }
    }

    public class ShoppingCartModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("href")]
        public string? Href { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("lastUpdateDate")]
        public DateOnly? LastUpdateDate { get; set; }

        [Required]
        [JsonProperty("shoppingCartExpiresDate")]
        public DateOnly? ShoppingCartExpiresDate { get; set; }

        [JsonProperty("relatedParty")]
        public List<RelatedPartyModel> RelatedParties { get; set; }

        // Sepetin içindeki tüm ürünler
        public List<ShoppingCartItemModel> ShoppingCartItems { get; set; }

        public ShoppingCartModel()
        {
            RelatedParties = new List<RelatedPartyModel>();
            ShoppingCartItems = new List<ShoppingCartItemModel>();
        }


    }    
}