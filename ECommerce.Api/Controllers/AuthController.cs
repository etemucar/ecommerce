using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Api.Models;
using ECommerce.Core.Responses;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Api.Controllers
{
    [Authorize]
    [Route("api/v1/auth")]
    [ApiController]
    public class AuthController : ECommerceControllerBase
    {
        private readonly IApplicationUserService _userService;
        private readonly IPartyService _partyService;
        private readonly IPartyRoleService _partyRoleService;

        private readonly bool _returnTokenInBody;

        public AuthController(
            IApplicationUserService userService, IPartyService partyService, IPartyRoleService partyRoleService, IHttpContextAccessor httpContextAccessor,
            IConfiguration config
        )
        {
            _userService = userService;
            _partyService = partyService;
            _partyRoleService = partyRoleService;
            _returnTokenInBody = config.GetValue<bool>("Auth:ReturnTokenInBody");
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("ApplicationUsername and password must be entered");

                var token = await _userService.AuthenticateAsync(loginModel.EMail, loginModel.Password);

                Response.Cookies.Append("auth", token.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, // Sadece HTTPS
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddHours(1 * 24 * 30),
                    Path = "/"
                });

                var refreshToken = await _userService.CreateRefreshTokenAsync(token.User.UserId);
                Response.Cookies.Append("refresh", refreshToken.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(30), // 30 gün
                    Path = "/api/v1/auth/refresh"
                });

                if (_returnTokenInBody)
                    return Ok(new { success = true, token = token.Token });
                else
                    return Ok(new { success = true });


            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse(ex.Message, "Error occurred."));

            }
        }

        [HttpPost("Refresh")]
        public async Task<IActionResult> Refresh()
        {
            try
            {
                // 1. refresh_token cookie'sini al
                var refreshToken = Request.Cookies["refresh"];
                if (string.IsNullOrEmpty(refreshToken))
                    return Unauthorized(new ErrorResponse("Refresh token eksik."));

                // 2. Token'ı doğrula
                var principal = _userService.ValidateToken(refreshToken);
                if (principal == null)
                    return Unauthorized(new ErrorResponse("Geçersiz refresh token."));

                // 3. token_type kontrolü
                var tokenType = principal.FindFirst("token_type")?.Value;
                if (tokenType != "refresh")
                    return Unauthorized(new ErrorResponse("Bu token refresh değil."));

                // 4. Kullanıcı bilgilerini al
                var userIdClaim = principal.FindFirst(ClaimTypes.Sid)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new ErrorResponse("Kullanıcı ID geçersiz."));

                // 5. Kullanıcıyı kontrol et (isteğe bağlı)
                var userDto = await _userService.FindOneAsync(x => x.Id == userId);
                if (userDto == null)
                    return Unauthorized(new ErrorResponse("Kullanıcı bulunamadı."));

                // 6. Yeni access_token üret
                var partyRoleDto = await _partyRoleService.FindOneAsync(x => x.Id == userDto.PartyRoleId, i => i.Include(p => p.Individual));
                string userName = partyRoleDto.Individual.Name + " " + partyRoleDto.Individual.LastName;

                var newAccessToken = _userService.CreateAccessToken(userName, userId, userDto.EMail);

                // 7. Yeni refresh_token üret (isteğe bağlı: rotating refresh)
                var newRefreshToken = _userService.CreateRefreshToken(userId);

                // 8. Yeni cookie'leri ekle
                Response.Cookies.Append("auth", newAccessToken.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = newAccessToken.Expiration,
                    Path = "/"
                });

                Response.Cookies.Append("refresh", newRefreshToken.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = newRefreshToken.Expiration,
                    Path = "/api/v1/auth/refresh"
                });

                // 9. Boş ama başarılı response
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResponse(ex.Message));
            }
        }


    }
}