using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto;
using ECommerce.Core.Converter;
using ECommerce.Core.Model;


namespace ECommerce.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/place")]
    public class PlaceController : ControllerBase
    {
        int _organizationId;

        private readonly IPlaceService _placeService; // Sizin servisiniz

        public PlaceController(
            ITenantService tenantService, IPlaceService placeService
        ) {
            _organizationId = tenantService.OrganizationId;             

            _placeService = placeService;
        }

        // POST /api/v1/place
        // Yeni bir yer (Place) kaynağı oluşturur.
        [HttpPost("NewPlace")]
        public async Task<ActionResult<PlaceDto>> NewPlace([FromBody] PlaceDto placeDto)
        {
            if (!ModelState.IsValid)
                throw new Exception("Gnl-001:Input veiables needed");
            
            Place place = await _placeService.FindOneAsync(x => x.Name == placeDto.Name && x.OrganizationId == _organizationId);
            if (place != null)
            {
                throw new Exception("Plc-001:Place exists");
            }
            placeDto.OrganizationId = _organizationId;
            placeDto.Id = await _placeService.AddAsync(placeDto.ToEntity());

            // 201 Created durum kodu ve yeni kaynağın konumunu döndür
            return CreatedAtAction(nameof(GetPlaceById), new { id = placeDto.Id }, placeDto);
        }

        // GET /api/v1/place/{id}
        // Belirli bir yer (Place) kaynağını getirir.
        [HttpGet("GetPlaceById{id}")]
        public async Task<ActionResult<PlaceDto>> GetPlaceById(int id)
        {
            var place = await _placeService.FindOneAsync(x => x.Id == id && x.OrganizationId == _organizationId);
            if (place == null)
            {
                return NotFound();
            }
            return Ok(place.ToDto());
        }
    }
}