using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Base;
using ECommerce.Core.Converter;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;

namespace ECommerce.Core.Controller
{
    public abstract class ECommerceControllerBase : Microsoft.AspNetCore.Mvc.Controller
    {
        //public async Task SignInAsAnonymousAsync()
        //{
        //    await SignInAsync("System", "System", "admin@system.net", "0");
        //}
        //public async Task SignOut()
        //{
        //    await HttpContext.SignOutAsync();
        //}

        //public async Task SignInAsync(string adi, string soyadi, string email, string id)
        //{
        //    var claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.Name, adi),
        //        new Claim(ClaimTypes.Email, email),
        //        new Claim(ClaimTypes.Surname, soyadi),
        //        new Claim(ClaimTypes.Sid, id)
        //    };

        //    var userIdentity = new ClaimsIdentity(claims, "login");
        //    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //    var principal = new ClaimsPrincipal(claimsIdentity);
        //    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties());
        //}
    }

    public abstract class ECommerceControllerBase<TEntity, TDto> : Microsoft.AspNetCore.Mvc.Controller
        where TEntity : ModelBase
        where TDto : DtoBase
    {
        //public Kullanici GetUserInfo()
        //{
        //    var kullanici = new Kullanici();
        //    var claimsIdentity = User.Identity as ClaimsIdentity;
        //    if (claimsIdentity != null)
        //    {
        //        try
        //        {
        //            kullanici.Adi = claimsIdentity.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value;
        //            kullanici.Soyadi = claimsIdentity.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname").Value;
        //            kullanici.Id = int.Parse(claimsIdentity.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid").Value);
        //        }
        //        catch { }
        //    }
        //    return kullanici;
        //}

        //private readonly IRepository<TEntity> _repository;

        //public ECommerceControllerBase(IRepository<TEntity> repository)
        //{
        //    _repository = repository;
        //}

        //public virtual async Task<ActionResult> Duzenle(int id)
        //{
        //    var result = await _repository.GetAsync(id).ToDtoAsync<TDto, TEntity>();
        //    return View(result);
        //}
        
        //[HttpPost]
        //public virtual async Task<ActionResult> Duzenle(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        await Task.Delay(500);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //public virtual async Task<ActionResult<IList<TDto>>> Index()
        //{
        //    var result = await _repository.GetAllAsync().ToDtoListAsync<TDto, TEntity>();
        //    return View(result);
        //}

        //public virtual async Task<ActionResult> Sil(int id)
        //{
        //    try
        //    {
        //        await _repository.RemoveByIdAsync(id);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //public virtual async Task<ActionResult> Sil(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        await Task.Delay(500);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}