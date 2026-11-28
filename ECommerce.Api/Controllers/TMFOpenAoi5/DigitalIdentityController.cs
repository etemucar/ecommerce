using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto.Request;
using ECommerce.Api.Models.TMFOpenApi5;

namespace ECommerce.Api.Controllers.TMFOpenApi5
{
    [Authorize]
    [Route("api/v5/digitalIdentityManagement")]
    [ApiController]
    public class DigitalIdentityController : ECommerceControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IDigitalIdentityService _digitalIdentityService;

        public DigitalIdentityController(
            IMapper mapper, IDigitalIdentityService digitalIdentityService
        )
        {
            _mapper = mapper;
            _digitalIdentityService = digitalIdentityService;
        }

        [HttpPost("CreateDigitalIdentity")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateDigitalIdentity([FromBody] DigitalIdentityModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // 1. API Model → Service Request DTO (AutoMapper otomatik yapacak)
            var request = _mapper.Map<DigitalIdentityCreateRequest>(model);

            // 2. Tüm iş serviste (transaction, validation, duplicate kod yok)
            var result = await _digitalIdentityService.CreateDigitalIdentityAsync(request);

            // 3. Geri dönüş (istersen yine model’e çevir)
            return Ok(result);
        }
    }
}