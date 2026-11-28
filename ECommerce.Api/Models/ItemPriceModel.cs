using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using ECommerce.Service.Dto;
using ECommerce.Core.Model;

namespace ECommerce.Api.Models
{

    public class Price
    {

        [JsonProperty("value")]
        public decimal Value { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        public Price()
        {

        }

        public Price(OfferPriceDto offerPriceDto, OfferPriceDetailDto offerPriceDetailDto)
        {
            Value = offerPriceDetailDto.Price;
            Unit = offerPriceDto.CurrencyCode;
        }

        public PriceAlteration PriceToPriceAlteration(OfferPriceDto offerPriceDto)
        {
            PriceAlteration priceAlteration = new PriceAlteration();
            priceAlteration.Name = offerPriceDto.Name;
            priceAlteration.Type = offerPriceDto.OfferPriceTypeCd;
            priceAlteration.AlterationPrice = this;
            return priceAlteration;
        }
    }

    public class PriceAlteration
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("price")]
        public Price AlterationPrice { get; set; }

        public PriceAlteration()
        {
            
        }

        public PriceAlteration(OfferPriceDto offerPriceDto, OfferPriceDetailDto offerPriceDetailDto)
        {
            Name = offerPriceDto.Name;
            Type = offerPriceDto.OfferPriceTypeCd;
            AlterationPrice = new Price(offerPriceDto, offerPriceDetailDto);
        }
    }

    public class ItemPriceModel
    {
        [JsonProperty("price")]
        public Price ItemPrice { get; set; }

        [JsonProperty("priceAlteration")]
        public List<PriceAlteration> PriceAlterations { get; set; }

        public ItemPriceModel()
        {
            ItemPrice = new Price();
            PriceAlterations = new List<PriceAlteration>();
        }

        public ItemPriceModel(List<OfferPriceDto> offerPriceDtos, List<OfferPriceDetailDto> offerPriceDetailDtos)
        {
            PriceAlterations = new List<PriceAlteration>();
            foreach (var offerPriceDto in offerPriceDtos)
            {
                if (offerPriceDto.OfferPriceTypeCd == "ONETIME")
                {
                    OfferPriceDetailDto offerPriceDetailDto = offerPriceDetailDtos.Find(x => x.OfferPriceId == offerPriceDto.Id);
                    ItemPrice = new Price(offerPriceDto, offerPriceDetailDto);
                }
                else
                {
                    OfferPriceDetailDto offerPriceDetailDto = offerPriceDetailDtos.Find(x => x.OfferPriceId == offerPriceDto.Id);
                    PriceAlteration PriceAlteration = new PriceAlteration(offerPriceDto, offerPriceDetailDto);
                    PriceAlterations.Add(PriceAlteration);
                }
            }
        }

        public ItemPriceDto CopyPriceAlterationToItemPriceDto(string entityType, int entityId, int offerPriceId, PriceAlteration priceAlteration)
        {
            ItemPriceDto entityDto = new ItemPriceDto();
            entityDto.EntityType = entityType;
            entityDto.EntityId = entityId;
            entityDto.OfferPriceId = offerPriceId;
            entityDto.OfferPriceTypeCd = priceAlteration.Type;
            entityDto.Price = ItemPrice.Value;
            entityDto.CurrencyCode = ItemPrice.Unit;
            return entityDto;
        }
    }

}
