using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;
using Newtonsoft.Json;

namespace ECommerce.Api.Models
{

    public class PlaceOfferRelModel
    {
        [JsonProperty("id")]
        public int PlaceId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("offerId")]
        public int OfferId { get; set; }

        [JsonProperty("offerStock")]
        public int OfferStock { get; set; }

        public PlaceOfferRelModel(PlaceDto placeDto, PlaceOfferRelDto placeOfferRelDto)
        {
            PlaceId = placeDto.Id;
            Name = placeDto.Name;
            OfferId = placeOfferRelDto.OfferId;
            OfferStock = placeOfferRelDto.OfferStock;
        }

    }
}