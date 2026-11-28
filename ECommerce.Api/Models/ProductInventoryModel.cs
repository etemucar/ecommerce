using ECommerce.Service.Dto;
using Newtonsoft.Json;

namespace ECommerce.Api.Models
{

    public class PlaceRefModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("@type")]
        public string Type { get; set; } = "Place";

        [JsonProperty("name")]
        public string Name { get; set; }

        public PlaceRefModel()
        {

        }

        public PlaceRefModel(PlaceDto placeDto, string href)
        {
            Id = placeDto.Id.ToString();
            Href = href;
            Type = "Place";
            Name = placeDto.Name;
        }

    }

    public class ProductRefModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("@type")]
        public string Type { get; set; } = "Product";

        [JsonProperty("name")]
        public string Name { get; set; }

        public ProductRefModel()
        {

        }

        public ProductRefModel(OfferDto offerDto, string href, string name)
        {
            Id = offerDto.Id.ToString();
            Href = href;
            Type = "Product";
            Name = name;
        }
    }

    public class ProductInventoryModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("@type")]
        public string Type { get; set; } = "ProductInventory";

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("place")]
        public PlaceRefModel Place { get; set; }

        [JsonProperty("product")]
        public ProductRefModel Product { get; set; }

        public ProductInventoryModel(PlaceOfferRelDto placeOfferRelDto, string href, PlaceDto placeDto, string placeHref, OfferDto productDto, string productHref, string productName)
        {
            Id = placeOfferRelDto.Id.ToString();
            Href = href;
            Type = "ProductInventory";
            Quantity = placeOfferRelDto.OfferStock;
            Place = new PlaceRefModel(placeDto, placeHref);
            Product = new ProductRefModel(productDto, productHref, productName);
        }
    }

    public class ProductInventoryUpdateModel
    {
        public int Quantity { get; set; }
    }    
    
}