using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;


namespace ECommerce.Api.Controllers
{
    [Authorize]
    [Route("api/v1/shoppingCart")]
    [ApiController]
    [AllowAnonymous]
    public class ShoppingCartController : ECommerceControllerBase
    {
        int _organizationId;

        private readonly IPartyRoleService _partyRoleService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IShoppingCartItemService _shoppingCartItemService;
        private readonly IRelatedPartyService _relatedPartyService;
        private readonly IOfferSrelService _offerSrelService;
        private readonly IOfferOfferPriceRelService _offerOfferPriceRelService;

        public ShoppingCartController(
            ITenantService tenantService, IPartyRoleService partyRoleService, IShoppingCartService shoppingCartService,
            IShoppingCartItemService shoppingCartItemService, IRelatedPartyService relatedPartyService, IOfferSrelService offerSrelService,
            IOfferOfferPriceRelService offerOfferPriceRelService
        )
        {
            _organizationId = tenantService.OrganizationId;             

            _partyRoleService = partyRoleService;
            _shoppingCartService = shoppingCartService;
            _shoppingCartItemService = shoppingCartItemService;
            _relatedPartyService = relatedPartyService;
            _offerSrelService = offerSrelService;
            _offerOfferPriceRelService = offerOfferPriceRelService;

        }
/*

        [HttpPost("NewShoppingCart")]
        [ProducesResponseType(typeof(ShoppingCartDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> NewShoppingCart([FromBody] ShoppingCartModel shoppingCartModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            ShoppingCartDto shoppingCartDto = shoppingCartModel.Copy2ShoppingCartDto();

            foreach (RelatedPartyDto relatedPartyDto in shoppingCartModel.RelatedParties)
            {
                if (relatedPartyDto.Role == "CUSTOMER")
                {
                    shoppingCartDto.PartyId = StringExtension.ToInt32(relatedPartyDto.PartyId);
                    PartyRole partyRole = await _partyRoleService.FindOneAsync(x => x.PartyId == shoppingCartDto.PartyId && x.PartyRoleTypeId == 4);
                    shoppingCartDto.PartyRoleId = partyRole.Id;
                    shoppingCartDto.OrganizationId = _organizationId;
                }
                relatedPartyDto.Id = _relatedPartyService.Add(relatedPartyDto.ToEntity());
            }            

            shoppingCartDto.Id = _shoppingCartService.Add(shoppingCartDto.ToEntity());

            foreach (ShoppingCartItemModel shoppingCartItemModel in shoppingCartModel.ShoppingCartItems)
            {
                ShoppingCartItemDto shoppingCartItemDto = shoppingCartItemModel.CopyToShoppingCartItemDto(shoppingCartDto.Id);
                shoppingCartItemDto.Id = _shoppingCartItemService.Add(shoppingCartItemDto.ToEntity());
                OfferSrelDto offerSrelDto = _offerSrelService.FindOne(x => x.Id == shoppingCartItemDto.OfferSrelId).ToDto();
                List<OfferOfferPriceRel> offerPriceList = _offerOfferPriceRelService.Find(x => x.OfferFromId == offerSrelDto.OfferFromId && x.OfferToId == offerSrelDto.OfferToId, include: i => i.Include(p => p.OfferPrice)).ToList();
            }

            return CreatedAtAction(nameof(GetShoppingCart), new { id = shoppingCartDto.Id }, shoppingCartDto);
        }

        [HttpGet("GetShoppingCart{id}")]
        [ProducesResponseType(typeof(ShoppingCartDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetShoppingCart(string id)
        {

            var shoppimhCart = await _shoppingCartService.FindOneAsync(x => x.Id == Int32.Parse(id));

            if (shoppimhCart == null)
            {
                return NotFound();
            }

            return Ok(shoppimhCart.ToDto());

        }        
*/

    }
}

