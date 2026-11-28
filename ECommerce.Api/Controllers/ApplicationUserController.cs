using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto;
using ECommerce.Core.Converter;

namespace ECommerce.Api.Controllers
{
    [Authorize]
    [Route("api/controller")]
    [ApiController]    
    public class ApplicationUserController : ECommerceControllerBase
    {
        IApplicationUserService _userService;
        IPermissionService _PermissionService;

        public ApplicationUserController(IApplicationUserService userService, IPermissionService PermissionService)
        {
            _userService = userService;
            _PermissionService = PermissionService;
        }

        [HttpGet("ApplicationUser/{id}")]
        public async Task<ActionResult> ApplicationUser(int id)
        {
            var user = await _userService.FindOneAsync(x => x.Id == id);

            if (user == null)
            {
                return NoContent();
            }

            return Ok(user.ToDto());
        }        
/*
        [HttpPatch("Uye/{id}")]
        public async Task<ActionResult> UyeGuncelle(int id, JsonPatchDocument<UyeModelDto> patchDoc)
        {

            if (patchDoc == null)
            {
                return NotFound();
            }

            var uye = await _kullaniciService.FindOneAsync(x => x.Id == id);

            if (uye == null)
            {
                return NotFound();
            }     

            UyeModelDto uyeModelDto = uye.ToUyeModel();

            patchDoc.ApplyTo(uyeModelDto, ModelState);

            if (uye.Telefonu != uyeModelDto.Telefonu)
            {
               ModelState.AddModelError(nameof(uye.Telefonu), "Cep telefonu bilgisini değiştiremezsiniz");
               return ValidationProblem(ModelState);
            }

            if (!TryValidateModel(uyeModelDto))
            {
                return ValidationProblem(ModelState);
            }

            uye.CopyFrom(uyeModelDto.ToEntity());
            
            await _kullaniciService.AddOrUpdateAsync(uye);

            return Ok(uyeModelDto);
        }        

        private List<SabitTanimDetay>OzellikDegerleriAl(SabitTanim st)
        {
            IEnumerable<SabitTanimDetay> std = null;
            if (st != null)
            {
                std = _sabitTanimDetayService.Find(x => x.SabitTanimId == st.Id, o => o.OrderByDescending(r => r.Id));
                foreach (var item in std)
                {
                    IEnumerable<SabitTanimDetayDeger> stdd = _sabitTanimDetayDegerService.Find(x => x.SabitTanimDetayId == item.Id);
                    if (stdd != null)
                        item.SabitTanimDetayDegerleri = (ICollection<SabitTanimDetayDeger>)stdd;
                }

                //if (std != null)
                //    uyeDto.SabitTanimDetaylar = (IList<SabitTanimDetayDto>)std;
            }
            List<SabitTanimDetay> stdList = new List<SabitTanimDetay>();
            if (std != null)
                stdList = std.ToList();

            return stdList;
        }

        [HttpGet("UyeOzellik/{id}")]
        public async Task<ActionResult> UyeOzellik(int id)
        {

            var st = _sabitTanimService.FindOne(x => x.Adi == "OZELLIKLER");
            List<SabitTanimDetay> ozellik = OzellikDegerleriAl(st);

            IEnumerable<KullaniciOzellik> oList = null;
            oList = (await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id))).Where(x => ozellik.Any(o => o.Id == x.SabitTanimDetayId)).ToList();

            if (oList == null)
            {
                return NoContent();
            }

            return Ok(oList);
        }

        [HttpPatch("UyeOzellik/{uyeId}/{uyeOzellikId}")]                       
        public async Task<ActionResult> UyeOzellikGuncelle(int uyeId, int uyeOzellikId, JsonPatchDocument<KullaniciOzellikDto> patchDoc)
        {

            if (patchDoc == null)
            {
                return NotFound();
            }

            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
            if (uye == null)
            {
                return NotFound();
            }     

            
            var uyeOzellik  = await _kullaniciOzellikService.FindOneAsync(x => x.KullaniciId == uye.Id && x.SabitTanimDetayId == uyeOzellikId);
            if (uyeOzellik == null)
            {
                SabitTanimDetay ozellik = await _sabitTanimDetayService.FindOneAsync(x => x.Id == uyeOzellikId);
                if (ozellik == null)
                {
                    return NoContent();
                }
                else
                {
                    uyeOzellik = new KullaniciOzellik();
                    uyeOzellik.KullaniciId = uye.Id;                            
                    uyeOzellik.SabitTanimDetayId = uyeOzellikId;
                }
            }

            KullaniciOzellikDto uyeOzellikDto = uyeOzellik.ToDto();

            patchDoc.ApplyTo(uyeOzellikDto, ModelState);

            if (!TryValidateModel(uyeOzellikDto))
            {
                return ValidationProblem(ModelState);
            }
            if(uye.Id != uyeOzellikDto.KullaniciId)
            {
                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
            }

            SabitTanimDetayDeger ozellikDegeri = await _sabitTanimDetayDegerService.FindOneAsync(x => x.SabitTanimDetayId == uyeOzellikId && x.Id == uyeOzellikDto.SabitTanimDetayDegerId);
            if (ozellikDegeri == null)
            {
                return NoContent();
            }

            await _kullaniciOzellikService.AddOrUpdateAsync(uyeOzellikDto.ToEntity());

            return await UyeOzellik(uyeId);

        }
        
        [HttpGet("UyeBolge/{id}")]
        public async Task<ActionResult> UyeBolge(int id)
        {

            var st = _sabitTanimService.FindOne(x => x.Adi == "BOLGELER");
            List<SabitTanimDetay> ozellik = OzellikDegerleriAl(st);

            IEnumerable<KullaniciOzellik> oList = null;
            oList = (await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id))).Where(x => ozellik.Any(o => o.Id == x.SabitTanimDetayId)).ToList();

            if (oList == null)
            {
                return NoContent();
            }

            return Ok(oList);
        }

        [HttpPatch("UyeBolge/{uyeId}/{uyeBolgeId}")]                       
        public async Task<ActionResult> UyeBolgeGuncelle(int uyeId, int uyeBolgeId, JsonPatchDocument<KullaniciOzellikDto> patchDoc)
        {

            if (patchDoc == null)
            {
                return NotFound();
            }

            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
            if (uye == null)
            {
                return NotFound();
            }     

            
            var uyeOzellik  = await _kullaniciOzellikService.FindOneAsync(x => x.KullaniciId == uye.Id && x.SabitTanimDetayId == uyeBolgeId);
            if (uyeOzellik == null)
            {
                SabitTanimDetay ozellik = await _sabitTanimDetayService.FindOneAsync(x => x.Id == uyeBolgeId);
                if (ozellik == null)
                {
                    return NoContent();
                }
                else
                {
                    uyeOzellik = new KullaniciOzellik();
                    uyeOzellik.KullaniciId = uye.Id;                            
                    uyeOzellik.SabitTanimDetayId = uyeBolgeId;
                }
            }

            KullaniciOzellikDto uyeOzellikDto = uyeOzellik.ToDto();

            patchDoc.ApplyTo(uyeOzellikDto, ModelState);

            if (!TryValidateModel(uyeOzellikDto))
            {
                return ValidationProblem(ModelState);
            }
            if(uye.Id != uyeOzellikDto.KullaniciId)
            {
                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
            }

            SabitTanimDetayDeger ozellikDegeri = await _sabitTanimDetayDegerService.FindOneAsync(x => x.SabitTanimDetayId == uyeBolgeId && x.Id == uyeOzellikDto.SabitTanimDetayDegerId);
            if (ozellikDegeri == null)
            {
                return NoContent();
            }

            await _kullaniciOzellikService.AddOrUpdateAsync(uyeOzellikDto.ToEntity());

            return await UyeOzellik(uyeId);

        }

        [HttpGet("UyeFoto/{id}")]
        public async Task<ActionResult> UyeFoto(int id)
        {
            KullaniciFoto klncF = new KullaniciFoto();
            IEnumerable<KullaniciFoto> oList = null;
            klncF.KullaniciId = id;
            oList = await _kullaniciFotoService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
            if (oList == null)
            {
                return NoContent();
            }

            return Ok(oList);
        }   

        [HttpPost("UyeFotoGuncelle")]
        public async Task<ActionResult> UyeFotoGuncelle(int uyeId, int uyeFotoId, JsonPatchDocument<KullaniciFotoDto> patchDoc)
        {
            if (patchDoc == null)
            {
                return NotFound();
            }

            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
            if (uye == null)
            {
                return NotFound();
            }     

            
            var uyeFoto  = await _kullaniciFotoService.FindOneAsync(x => x.KullaniciId == uye.Id && x.Id == uyeFotoId);
            if (uyeFoto == null)
            {
                uyeFoto = new KullaniciFoto();
                uyeFoto.KullaniciId = uye.Id;                            
            }            

            KullaniciFotoDto uyeFotoDto = uyeFoto.ToDto();

            patchDoc.ApplyTo(uyeFotoDto, ModelState);

            if (!TryValidateModel(uyeFotoDto))
            {
                return ValidationProblem(ModelState);
            }

            if(uye.Id != uyeFotoDto.Id)
            {
                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
            }

            await _kullaniciFotoService.AddOrUpdateAsync(uyeFotoDto.ToEntity());

            return await UyeFoto(uyeId);

        }

        [HttpGet("UyeTum/{id}")]
        public async Task<ActionResult> UyeTum(int id)
        {
            var uye = await _kullaniciService.FindOneAsync(x => x.Id == id);

            if (uye != null)
            {
                var uOzl = await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
                if (uOzl != null)
                    uye.Ozellikler = (ICollection<KullaniciOzellik>)uOzl;
                var uFoto = await _kullaniciFotoService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
                if (uFoto != null)
                    uye.KullaniciFoto = (ICollection<KullaniciFoto>)uFoto;
            }

            //sabitTanimDetayDegerService = sabitTanimDetayDegerService;
            var uyeDto = uye.ToDto();
            return Ok(uyeDto);
        }        
*/        

     }
}

