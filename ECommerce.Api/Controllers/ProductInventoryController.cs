using Microsoft.AspNetCore.Mvc;
using ECommerce.Service.Contracts;
using ECommerce.Api.Models;
using ECommerce.Core.Converter;
using ECommerce.Core.Model;
using ECommerce.Service.Dto;
using Microsoft.EntityFrameworkCore;


namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Route("api/v1/productInventory")]
    public class ProductInventoryController : ControllerBase
    {
        int _organizationId;

        private readonly IPlaceService _placeService;
        private readonly IOfferService _offerService;
        private readonly IPlaceOfferRelService _placeOfferRelService;

        public ProductInventoryController(
            ITenantService tenantService,
            IPlaceService placeService, IOfferService offerService, IPlaceOfferRelService placeOfferRelService
        )
        {
            _organizationId = tenantService.OrganizationId;

            _placeService = placeService;
            _offerService = offerService;
            _placeOfferRelService = placeOfferRelService;


        }

        [HttpPost("NewProductInventory")]
        public async Task<ActionResult<ProductInventoryModel>> NewProductInventory([FromBody] ProductInventoryModel productInventoryModel)
        {
            if (!ModelState.IsValid)
                throw new Exception("Gnl-001:Input veiables needed");



            Place place = await _placeService.FindOneAsync(x => x.Id == StringExtension.ToInt32(productInventoryModel.Place.Id) && x.OrganizationId == _organizationId);
            Offer offer = await _offerService.FindOneAsync(x => x.Id == StringExtension.ToInt32(productInventoryModel.Product.Id) && x.OrganizationId == _organizationId, include: i => i.Include(p => p.ProductSpec));
            if (place == null || offer == null)
            {
                return NotFound("PrdInv-001:Not found");
            }


            PlaceOfferRelDto placeOfferRelDto = new PlaceOfferRelDto(place.Id, offer.Id, productInventoryModel.Quantity);
            placeOfferRelDto.Id = await _placeOfferRelService.AddAsync(placeOfferRelDto.ToEntity());

            string url = $"{Request.Scheme}://{Request.Host}{Request.Path}".Replace(RouteData.Values["action"].ToString(), "");
            productInventoryModel.Id = placeOfferRelDto.Id.ToString();
            productInventoryModel.Href = $"{url}GetProductInventory/{placeOfferRelDto.Id}";
            productInventoryModel.Place = new PlaceRefModel(place.ToDto(), $"{url}GetPlaceRef/{place.Id}");
            productInventoryModel.Product = new ProductRefModel(offer.ToDto(), $"{url}GetProductRef/{offer.Id}", offer.ProductSpec.Name);

            return CreatedAtAction(nameof(GetProductInventory), new { id = productInventoryModel.Id }, productInventoryModel);
        }

        [HttpGet("GetProductInventory/{offerId}")]
        public async Task<ActionResult<List<ProductInventoryModel>>> GetProductInventory(int offerId)
        {
            if (!ModelState.IsValid)
                throw new Exception("Gnl-001:Input veiables needed");

            Offer offer = await _offerService.FindOneAsync(x => x.Id == offerId && x.OrganizationId == _organizationId, include: i => i.Include(p => p.ProductSpec));
            if (offer == null)
            {
                return NotFound("PrdInv-001:Not found");
            }

            List<ProductInventoryModel> productInventoryModelList = new List<ProductInventoryModel>();
            string url = $"{Request.Scheme}://{Request.Host}{Request.Path}";

            IEnumerable<PlaceOfferRel> placeOfferRels = await _placeOfferRelService.FindAsync(x => x.OfferId == offerId, include: i => i.Include(p => p.Place));
            foreach (PlaceOfferRel placeOfferRel in placeOfferRels)
            {
                ProductInventoryModel productInventoryModel = new ProductInventoryModel(placeOfferRel.ToDto(), $"{url}GetProductInventory/{placeOfferRel.Id}", placeOfferRel.Place.ToDto(), $"{url}GetPlaceRef/{placeOfferRel.Place.Id}", offer.ToDto(), $"{url}/GetProductRef{offer.Id}", offer.ProductSpec.Name);
                productInventoryModelList.Add(productInventoryModel);
            }

            return Ok(productInventoryModelList);
        }

        [HttpGet("GetPlaceRef/{id}")]
        public async Task<ActionResult<PlaceRefModel>> GetPlaceRef(int id)
        {
            if (!ModelState.IsValid)
                throw new Exception("Gnl-001:Input veiables needed");

            Place place = await _placeService.FindOneAsync(x => x.Id == id && x.OrganizationId == _organizationId);
            if (place == null)
            {
                return NotFound("PrdInv-001:Not found");
            }

            string url = $"{Request.Scheme}://{Request.Host}{Request.Path}";
            PlaceRefModel placeRefModel = new PlaceRefModel(place.ToDto(), $"{url}");

            return Ok(placeRefModel);

        }

        [HttpGet("GetProductRef/{id}")]
        public async Task<ActionResult<PlaceRefModel>> GetProductRef(int id)
        {
            if (!ModelState.IsValid)
                throw new Exception("Gnl-001:Input veiables needed");

            Offer offer = await _offerService.FindOneAsync(x => x.Id == id && x.OrganizationId == _organizationId, include: i => i.Include(p => p.ProductSpec));
            if (offer == null)
            {
                return NotFound("PrdInv-001:Not found");
            }
            string url = $"{Request.Scheme}://{Request.Host}{Request.Path}";
            ProductRefModel productRefModel = new ProductRefModel(offer.ToDto(), $"{url}", offer.ProductSpec.Name);

            return Ok(productRefModel);

        }

        [HttpPatch("UpdateProductInventory{id}")]
        public async Task<IActionResult> UpdateProductInventory(int id, [FromBody] ProductInventoryUpdateModel productInventoryUpdateModel)
        {
            PlaceOfferRel placeOfferRel = await _placeOfferRelService.FindOneAsync(x => x.Id == id, include: i => i.Include(p => p.Place).Include(p => p.Offer).ThenInclude(p => p.ProductSpec));
            if (placeOfferRel == null)
            {
                return NotFound();
            }

            placeOfferRel.OfferStock = productInventoryUpdateModel.Quantity;
            await _placeOfferRelService.UpdateAsync(placeOfferRel);

            string path = $"{Request.Scheme}://{Request.Host}{Request.Path}";
            string url = path.Substring(0, path.IndexOf(RouteData.Values["action"].ToString()));

            ProductInventoryModel productInventoryModel = new ProductInventoryModel(placeOfferRel.ToDto(), $"{url}GetProductInventory/{placeOfferRel.Id}", placeOfferRel.Place.ToDto(), $"{url}GetPlaceRef/{placeOfferRel.Place.Id}", placeOfferRel.Offer.ToDto(), $"{url}/GetProductRef{placeOfferRel.Offer.Id}", placeOfferRel.Offer.ProductSpec.Name);

            return NoContent();
        }

        [HttpDelete("DeleteProductInventory{id}")]
        public async Task<IActionResult> DeleteProductInventory(int id)
        {
            PlaceOfferRel placeOfferRel = await _placeOfferRelService.FindOneAsync(x => x.Id == id);
            if (placeOfferRel == null)
            {
                return NotFound();
            }
            placeOfferRel.IsDeleted = 1;
            await _placeOfferRelService.UpdateAsync(placeOfferRel);

            return NoContent();
        }

/*

                                                                // PATCH /api/v1/productInventory/{id}
                                                                // Mevcut bir envanter kaydının stok miktarını günceller.
                                                                [HttpPatch("{id}")]
                                                                public async Task<IActionResult> UpdateProductInventory(int id, [FromBody] ProductInventoryUpdateDto updateDto)
                                                                {
                                                                    var inventory = await _productInventoryService.FindByIdAsync(id);

                                                                    if (inventory == null)
                                                                    {
                                                                        return NotFound();
                                                                    }

                                                                    inventory.OfferStock = updateDto.Quantity;

                                                                    await _productInventoryService.UpdateAsync(inventory);

                                                                    return NoContent();
                                                                }

                                                                // DELETE /api/v1/productInventory/{id}
                                                                // Belirli bir envanter kaydını siler.
                                                                [HttpDelete("{id}")]
                                                                public async Task<IActionResult> DeleteProductInventory(int id)
                                                                {
                                                                    var inventory = await _productInventoryService.FindByIdAsync(id);
                                                                    if (inventory == null)
                                                                    {
                                                                        return NotFound();
                                                                    }

                                                                    await _productInventoryService.RemoveAsync(inventory);

                                                                    return NoContent();
                                                                }
                                                        */
    }
}