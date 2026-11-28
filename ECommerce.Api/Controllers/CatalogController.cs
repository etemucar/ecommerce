using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto;
using ECommerce.Api.Models;
using ECommerce.Api.Utils; 
using ECommerce.Core.Responses;
using ECommerce.Core.Converter;


namespace ECommerce.Api.Controllers
{
    [Authorize]
    [Route("api/v1/catalog")]
    [ApiController]
    [AllowAnonymous]
    public class CatalogController : ECommerceControllerBase
    {
        private int _organizationId;    

        private readonly IOrganizationService _organizationService;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductSpecService _productSpecService;
        private readonly IOfferService _offerService;
        private readonly IContentService _contentService;
        private readonly IMediaService _mediaService;
        private readonly IMediaAttachmentService _mediaAttachmentService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizableFieldsService _localizableFieldsService;
        private readonly IProductCategoryProductSpecRelService _productCategoryProductSpecRelService;
        private readonly IOfferPriceService _offerPriceService;
        private readonly IOfferPriceDetailService _offerPriceDetailService;
        private readonly IOfferSrelService _offerSrelService;
        private readonly IOfferOfferPriceRelService _offerOfferPriceRelService;
        private readonly IProductSpecVolumeService _productSpecVolumeService;
        private readonly IPlaceOfferRelService _placeOfferRelService;
        private readonly ICharSpecService _charSpecService;
        private readonly ICharSpecValueService _charSpecValueService;
        private readonly ICharSpecUseService _charSpecUseService;
        private readonly ICharSpecValueUseService _charSpecValueUseService;

        public CatalogController(
            ITenantService tenantService, IOrganizationService organizationService,
            IProductCategoryService productCategoryService, IProductSpecService productSpecService, IOfferService offerService,
            IContentService contentService, IMediaService mediaService, IMediaAttachmentService mediaAttachmentService,
            ILocalizationService localizationService, ILocalizableFieldsService localizableFieldsService,
            IProductCategoryProductSpecRelService productCategoryProductSpecRelService,
            IOfferPriceService offerPriceService, IOfferPriceDetailService offerPriceDetailService,
            IOfferSrelService offerSrelService, IOfferOfferPriceRelService offerOfferPriceRelService,
            IProductSpecVolumeService productSpecVolumeService, IPlaceOfferRelService placeOfferRelService,
            ICharSpecService charSpecService, ICharSpecValueService charSpecValueService,
            ICharSpecUseService charSpecUseService, ICharSpecValueUseService charSpecValueUseService
        )
        {
            _organizationId = tenantService.OrganizationId;

            _organizationService = organizationService;
            _productCategoryService = productCategoryService;
            _productSpecService = productSpecService;
            _offerService = offerService;
            _contentService = contentService;
            _mediaService = mediaService;
            _mediaAttachmentService = mediaAttachmentService;
            _localizationService = localizationService;
            _localizableFieldsService = localizableFieldsService;
            _productCategoryProductSpecRelService = productCategoryProductSpecRelService;
            _offerPriceService = offerPriceService;
            _offerPriceDetailService = offerPriceDetailService;
            _offerSrelService = offerSrelService;
            _offerOfferPriceRelService = offerOfferPriceRelService;
            _productSpecVolumeService = productSpecVolumeService;
            _placeOfferRelService = placeOfferRelService;
            _charSpecService = charSpecService;
            _charSpecValueService = charSpecValueService;
            _charSpecUseService = charSpecUseService;
            _charSpecValueUseService = charSpecValueUseService;
        }

        [HttpPost("NewCategory")]
        public async Task<IActionResult> NewCategory(ProductCategoryDto productCategoryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var prodCategory = await _productCategoryService.FindOneAsync(x => x.ProductCategoryCd == productCategoryDto.ProductCategoryCd && x.OrganizationId == _organizationId);
                if (prodCategory != null)
                {
                    throw new Exception("Ctlg-001:Product spec exists");
                }

                productCategoryDto.Id = _productCategoryService.Add(productCategoryDto.ToEntity());
                Utilities.AddLocalizationValue(_localizationService, _localizableFieldsService, productCategoryDto.ToEntity(), Request.Headers["Accept-Language"].ToString());
                return Ok(new SuccessDataResponse<ProductCategoryDto>(productCategoryDto));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewProductSpec")]
        public async Task<IActionResult> NewProductSpec(ProductSpecModel productSpecModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                ProductSpecDto productSpecDto = productSpecModel.CopyToProductSpecDto();
                productSpecDto.OrganizationId = _organizationId;
                var prodSpec = await _productSpecService.FindOneAsync(x => x.ProductSpecCd == productSpecDto.ProductSpecCd && x.OrganizationId == _organizationId);
                if (prodSpec != null)
                {
                    throw new Exception("Ctlg-001:Product spec exists");
                }

                productSpecDto.Id = _productSpecService.Add(productSpecDto.ToEntity());
                Utilities.AddLocalizationValue(_localizationService, _localizableFieldsService, productSpecDto.ToEntity(), Request.Headers["Accept-Language"].ToString());

                ProductCategoryProductSpecRelDto productCategoryProductSpecRelDto = new ProductCategoryProductSpecRelDto();
                productCategoryProductSpecRelDto.ProductCategoryId = productSpecModel.ProductCategoryId;
                productCategoryProductSpecRelDto.ProductSpecId = productSpecDto.Id;
                productCategoryProductSpecRelDto.Priority = 1;
                productCategoryProductSpecRelDto.IsDefault = productSpecModel.IsDefaultCategory;
                productCategoryProductSpecRelDto.Id = _productCategoryProductSpecRelService.Add(productCategoryProductSpecRelDto.ToEntity());

                foreach (var productSpecVolume in productSpecModel.ProductSpecVolumes)
                {
                    productSpecVolume.ProductSpecId = productSpecDto.Id;
                    productSpecVolume.Id = _productSpecVolumeService.Add(productSpecVolume.ToEntity());
                }
                

                return Ok(new SuccessDataResponse<ProductSpecModel>(productSpecModel));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewOfferPrice")]
        public async Task<IActionResult> NewOfferPrice(OfferPriceModel OfferPriceModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                OfferPriceDto offerPriceDto = OfferPriceModel.CopyToOfferPriceDto();
                offerPriceDto.OrganizationId = _organizationId;
                offerPriceDto.Id = _offerPriceService.Add(offerPriceDto.ToEntity());

                OfferPriceDetailDto offerPriceDetailDto = OfferPriceModel.CopyToOfferPriceDetailDto();
                offerPriceDetailDto.OfferPriceId = offerPriceDto.Id;
                offerPriceDetailDto.Id = _offerPriceDetailService.Add(offerPriceDetailDto.ToEntity());

                return Ok(new SuccessDataResponse<OfferPriceModel>(OfferPriceModel));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("UpLoadMedia")]
        public async Task<IActionResult> UpLoadMedia(
            IFormFile file, IWebHostEnvironment env, IConfiguration config, IHttpContextAccessor accessor
        )
        {
            try
            {
                if (file is null || file.Length == 0)
                    throw new Exception("Ctlg-001:Empty file");

                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext))
                    return BadRequest(new ErrorResponse("Ctlg:002 Unsuported file type"));

                if (file.Length > 2 * 1024 * 1024) // 2 MB sınır örneği
                    return BadRequest(new ErrorResponse("Ctlg:003 File size exceeds allowed limit"));

                await using var readStream = file.OpenReadStream();

                var hash = await Utilities.ComputeSha256Async(readStream);
                if (await _mediaService.FindOneAsync(m => m.Hash == hash) != null)
                    return BadRequest(new ErrorResponse("Ctlg:004 File already exists"));

                var pHash = Utilities.ComputePerceptualHash(readStream);
                var media = await _mediaService.FindOneAsync(m => m.PHash == pHash);
                if (media != null)
                {
                    if (Utilities.HammingDistance(media.PHash, pHash) < 10)
                        return BadRequest(new ErrorResponse("Ctlg:004: File already exists"));
                }

                // 2. Benzersiz dosya adı
                var fileName = $"{Guid.NewGuid():N}{ext}";

                // 3a. Yerel diske kaydet (demo)
                var uploadRoot = Path.Combine(env.ContentRootPath, "uploads");
                Directory.CreateDirectory(uploadRoot);
                var fullPath = Path.Combine(uploadRoot, fileName);
                await using var stream = System.IO.File.Create(fullPath);
                await file.CopyToAsync(stream);

                var url = $"{Request.Scheme}://{Request.Host}{Request.Path}GetMedia/{fileName}".Replace(RouteData.Values["action"].ToString(), "");
                var fName = Path.GetFileNameWithoutExtension(file.FileName).ToLowerInvariant();
                MediaDto mediaDto = new MediaDto();
                mediaDto.MediaTypeCd = "Image";
                mediaDto.Url = url;
                mediaDto.Title = fName;
                mediaDto.OriginalFileName = fName;
                mediaDto.FileExtention = ext;
                mediaDto.Hash = hash;
                mediaDto.PHash = pHash;
                mediaDto.LanguageCd = Request.Headers["Accept-Language"].ToString();
                await _mediaService.AddAsync(mediaDto.ToEntity());

                return Ok(new SuccessResponse(url));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetMedia/{fileName}")]
        [AllowAnonymous]
        public async Task<ActionResult> GetMedia(
            string fileName, IWebHostEnvironment env, IConfiguration config
        )
        {
            var path = Path.Combine(env.ContentRootPath, "uploads", fileName);
            if (!System.IO.File.Exists(path))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(path);
            var mime = "Image"; // basit bir fonksiyonla eşleştirme
            return File(bytes, mime);

        }

        [HttpPost("NewProduct")]
        public async Task<IActionResult> NewProduct(BaseOfferModel baseOfferModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var prodSpec = await _productSpecService.FindOneAsync(x => x.Id == baseOfferModel.ProductSpecId && x.OrganizationId == _organizationId);
                if (prodSpec == null)
                {
                    throw new Exception("Ctlg-006:Product spec does not exists");
                }

                OfferDto productDto = baseOfferModel.CopyToProductDto();
                productDto.OfferCd = prodSpec.ProductSpecCd + "Prd";
                productDto.Id = _offerService.Add(productDto.ToEntity());
                ContentDto contentDto = baseOfferModel.CopyToContentDto(Request.Headers["Accept-Language"].ToString());
                contentDto.EntityId = productDto.Id;
                contentDto.Id = _contentService.Add(contentDto.ToEntity());
                int cnt = 1;
                foreach (int media in baseOfferModel.Medias)
                {
                    MediaAttachmentDto mediaAttachmentDto = new MediaAttachmentDto();
                    mediaAttachmentDto.MediaId = media;
                    mediaAttachmentDto.EntityType = "PRODUCT";
                    mediaAttachmentDto.EntityId = productDto.Id;
                    mediaAttachmentDto.MediaId = media;
                    mediaAttachmentDto.Priority = cnt;
                    mediaAttachmentDto.IsDefault = cnt == 1 ? 1 : 0;
                    mediaAttachmentDto.MetaData = "sonra bakarız";
                    mediaAttachmentDto.ValidFrom = baseOfferModel.ValidFrom;
                    mediaAttachmentDto.ValidThru = baseOfferModel.ValidThru;
                    mediaAttachmentDto.Id = _mediaAttachmentService.Add(mediaAttachmentDto.ToEntity());
                    cnt++;
                }

                return Ok(new SuccessDataResponse<BaseOfferModel>(baseOfferModel));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewOffer")]
        public async Task<IActionResult> NewOffer(BaseOfferModel baseOfferModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                OfferDto offerDto = baseOfferModel.CopyToOfferDto();
                offerDto.OrganizationId = _organizationId;
                offerDto.Id = _offerService.Add(offerDto.ToEntity());
                return Ok(new SuccessDataResponse<BaseOfferModel>(baseOfferModel));

            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewOfferSrel")]
        public async Task<IActionResult> NewOfferSrel(OfferSrelDto offerSrelDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                offerSrelDto.Id = _offerSrelService.Add(offerSrelDto.ToEntity());
                return Ok(new SuccessDataResponse<OfferSrelDto>(offerSrelDto));

            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewOfferOfferPriceRel")]
        public async Task<IActionResult> NewOfferOfferPriceRel(OfferOfferPriceRelDto offerOfferPriceRelDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                offerOfferPriceRelDto.Id = _offerOfferPriceRelService.Add(offerOfferPriceRelDto.ToEntity());
                return Ok(new SuccessDataResponse<OfferOfferPriceRelDto>(offerOfferPriceRelDto));

            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewBaseOffer")]
        public async Task<IActionResult> NewBaseOffer(BaseOfferModel baseOfferModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var kmpOffer = await _offerService.FindOneAsync(x => x.OfferCd == "KMP" && x.OrganizationId == _organizationId);
                if (kmpOffer == null)
                {
                    OfferDto kmpOfferDto = new OfferDto();
                    kmpOfferDto.OrganizationId = _organizationId;
                    kmpOfferDto.OfferCd = "KMP";
                    kmpOfferDto.OfferTypeCd = "SIMPLE";
                    kmpOfferDto.Description = "Baz kampanya";
                    kmpOfferDto.ValidFrom = DateOnly.MinValue;
                    kmpOfferDto.ValidThru = DateOnly.MaxValue;
                    kmpOfferDto.Id = _offerService.Add(kmpOfferDto.ToEntity());
                    kmpOffer = kmpOfferDto.ToEntity();
                }

                var prodSpec = await _productSpecService.FindOneAsync(x => x.Id == baseOfferModel.ProductSpecId && x.OrganizationId == _organizationId);
                if (prodSpec == null)
                {
                    throw new Exception("Ctlg-006:Product spec does not exists");
                }

                OfferDto productDto = baseOfferModel.CopyToProductDto();
                productDto.OfferCd = baseOfferModel.OfferCdPrefix + prodSpec.ProductSpecCd.ToLower() + baseOfferModel.OfferCdPostfix;
                productDto.OrganizationId = _organizationId;
                productDto.Id = _offerService.Add(productDto.ToEntity());
                ContentDto contentDto = baseOfferModel.CopyToContentDto(Request.Headers["Accept-Language"].ToString());
                contentDto.EntityId = productDto.Id;
                contentDto.Id = _contentService.Add(contentDto.ToEntity());
                int cnt = 1;
                foreach (int media in baseOfferModel.Medias)
                {
                    MediaAttachmentDto mediaAttachmentDto = new MediaAttachmentDto();
                    mediaAttachmentDto.MediaId = media;
                    mediaAttachmentDto.EntityType = "PRODUCT";
                    mediaAttachmentDto.EntityId = productDto.Id;
                    mediaAttachmentDto.MediaId = media;
                    mediaAttachmentDto.Priority = cnt;
                    mediaAttachmentDto.IsDefault = cnt == 1 ? 1 : 0;
                    mediaAttachmentDto.MetaData = "sonra bakarız";
                    mediaAttachmentDto.ValidFrom = baseOfferModel.ValidFrom;
                    mediaAttachmentDto.ValidThru = baseOfferModel.ValidThru;
                    mediaAttachmentDto.Id = _mediaAttachmentService.Add(mediaAttachmentDto.ToEntity());
                    cnt++;
                }

                OfferSrelDto offerSrelDto = new OfferSrelDto();
                offerSrelDto.OfferFromId = kmpOffer.Id;
                offerSrelDto.OfferToId = productDto.Id;
                offerSrelDto.OfferSrelTypeCd = "ICERIR";
                offerSrelDto.ValidFrom = baseOfferModel.ValidFrom;
                offerSrelDto.ValidThru = baseOfferModel.ValidThru;
                offerSrelDto.Id = _offerSrelService.Add(offerSrelDto.ToEntity());


                foreach (int price in baseOfferModel.Prices)
                {
                    var offerPrice = await _offerPriceService.FindOneAsync(x => x.Id == price);
                    if (offerPrice != null)
                    {
                        OfferOfferPriceRelDto offerOfferPriceRelDto = new OfferOfferPriceRelDto();
                        offerOfferPriceRelDto.OfferFromId = kmpOffer.Id;
                        offerOfferPriceRelDto.OfferToId = productDto.Id;
                        offerOfferPriceRelDto.OfferPriceId = offerPrice.Id;
                        offerOfferPriceRelDto.ValidFrom = DateOnly.FromDateTime(DateTime.Now);
                        offerOfferPriceRelDto.ValidThru = DateOnly.MaxValue;
                        offerOfferPriceRelDto.Id = _offerOfferPriceRelService.Add(offerOfferPriceRelDto.ToEntity());
                    }
                }

                return Ok(new SuccessDataResponse<BaseOfferModel>(baseOfferModel));

            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewCharSpec")]
        public async Task<IActionResult> NewCharSpec(CharSpecModel charSpecModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var cs = _charSpecService.FindOne(x => x.OrganizationId == _organizationId && x.CharSpecCd == charSpecModel.CharSpecCd && x.CharSpecCategoryCd == charSpecModel.CharSpecCategoryCd);
                if (cs == null)
                {
                    CharSpecDto charSpecDto = charSpecModel.CopyToDto();
                    charSpecDto.OrganizationId = _organizationId;
                    charSpecDto.Id = _charSpecService.Add(charSpecDto.ToEntity());

                    foreach (var charSpecValueDto in charSpecModel.CharSpecValueDtos)
                    {
                        var csv = _charSpecValueService.FindOne(x => x.CharSpecValueCd == charSpecValueDto.CharSpecValueCd);
                        if (csv == null) {
                            charSpecValueDto.CharSpecId = charSpecDto.Id;
                            charSpecValueDto.Id = _charSpecValueService.Add(charSpecValueDto.ToEntity());
                        }
                        else
                            throw new Exception("Ctlg-007:Char spec value exists");
                    }


                }
                else
                    throw new Exception("Ctlg-009:Char spec exists");

                return Ok(new SuccessDataResponse<CharSpecModel>(charSpecModel));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewCharSpecValue")]
        public async Task<IActionResult> NewCharSpecValue(CharSpecValueDto charSpecValueDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var csv = _charSpecValueService.FindOne(x => x.CharSpecValueCd == charSpecValueDto.CharSpecValueCd);
                if (csv == null ) 
                    charSpecValueDto.Id = _charSpecValueService.Add(charSpecValueDto.ToEntity());
                else
                    throw new Exception("Ctlg-007:Char spec value exists");

                return Ok(new SuccessDataResponse<CharSpecValueDto>(charSpecValueDto));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewCharSpecUse")]
        public async Task<IActionResult> NewCharSpecUse(CharSpecUseModel charSpecUseModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                CharSpecUseDto charSpecUseDto = charSpecUseModel.CopyToDto();
                charSpecUseDto.Id = _charSpecUseService.Add(charSpecUseDto.ToEntity());

                foreach (var charSpecValueDto in charSpecUseModel.CharSpecValueDtos)
                {
                    if (charSpecValueDto.Id == 0)
                    {
                        var csv = _charSpecValueService.FindOne(x => x.CharSpecValueCd == charSpecValueDto.CharSpecValueCd);
                        if (csv == null)
                            charSpecValueDto.Id = _charSpecValueService.Add(charSpecValueDto.ToEntity());
                        else
                            throw new Exception("Ctlg-007:Char spec value exists");
                    }
                    CharSpecValueUseDto charSpecValueUseDto = new CharSpecValueUseDto(charSpecUseDto, charSpecValueDto);
                    charSpecValueUseDto.Id = _charSpecValueUseService.Add(charSpecValueUseDto.ToEntity());
                }

                return Ok(new SuccessDataResponse<CharSpecUseModel>(charSpecUseModel));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpPost("NewCharSpecValueUse")]
        public async Task<IActionResult> NewCharSpecValueUse(CharSpecValueUseDto charSpecValueUseDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var csvu = _charSpecValueUseService.Find(x => x.CharSpecUseId == charSpecValueUseDto.CharSpecUseId && x.CharSpecValueId == charSpecValueUseDto.CharSpecValueId);
                if (csvu == null)               
                    charSpecValueUseDto.Id = _charSpecValueUseService.Add(charSpecValueUseDto.ToEntity());
                else
                    throw new Exception("Ctlg-008:Entity spec value exists");


                return Ok(new SuccessDataResponse<CharSpecValueUseDto>(charSpecValueUseDto));
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }


        [HttpGet("GetOrganizationProducts/{organizationId}")]
        public ActionResult<IEnumerable<ProductModel>> GetOrganizationProducts(int organizationId)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");

                var organization = _organizationService.FindOne(x => x.Id == organizationId);
                if (organization == null)
                {
                    throw new Exception("Party-004:Organization not exists");
                }

                List<ProductModel> products = new List<ProductModel>();

                var offers = _offerService.Find(x => x.OrganizationId == organization.Id && x.OfferTypeCd == "BASE", include: i => i.Include(p => p.ProductSpec));
                foreach (var offer in offers)
                {
                    ProductModel productModel = new ProductModel();

                    productModel.ProductOfferId = offer.Id;
                    productModel.ProductOfferCd = offer.OfferCd;
                    productModel.ProductOfferDescription = offer.Description;
                    productModel.ProductSpecId = offer.ProductSpec.Id;
                    productModel.ProductSpecCd = offer.ProductSpec.ProductSpecCd;
                    productModel.ProductSpecDescription = offer.ProductSpec.Description;
                    productModel.ProductSpecName = offer.ProductSpec.Name;
                    productModel.ProductSpecTypeCd = offer.ProductSpec.ProductSpecTypeCd;

                    var charSpecs = _offerService.GetAllSpecs("ProductSpec", productModel.ProductSpecId).Where(t => t.CharSpecCd == "STOK_KODU");
                    foreach (var charSpec in charSpecs)
                    {
                        productModel.ProductStockCode = charSpec.CharSpecValueCd;    
                    }

                    var proSpecProCatRel = _productCategoryProductSpecRelService.FindOne(x => x.ProductSpecId == productModel.ProductSpecId, include: i => i.Include(p => p.ProductCategory));
                    productModel.ProductCategoryId = proSpecProCatRel.ProductCategory.Id;
                    productModel.ProductCategoryCd = proSpecProCatRel.ProductCategory.ProductCategoryCd;
                    productModel.ProductCategoryName = proSpecProCatRel.ProductCategory.Name;
                    productModel.ProductCategoryDescription = proSpecProCatRel.ProductCategory.Description;
                    var offerSrel = _offerSrelService.FindOne(x => x.OfferToId == offer.Id, include: i => i.Include(p => p.OfferFrom));
                    productModel.ProductId = offerSrel.Id;
                    productModel.CampaignOfferId = offerSrel.OfferFrom.Id;
                    productModel.CampaignOfferCd = offerSrel.OfferFrom.OfferCd;
                    productModel.CampaignOfferTypeCd = offerSrel.OfferFrom.OfferTypeCd;
                    productModel.CampaignOfferDescription = offerSrel.OfferFrom.Description;
                    productModel.CampaignValidFrom = offerSrel.OfferFrom.ValidFrom;
                    productModel.CampaignValidThru = offerSrel.OfferFrom.ValidThru;
                    productModel.ProductOfferCd = offer.OfferCd;
                    productModel.ProductOfferDescription = offer.Description;
                    var content = _contentService.FindOne(x => x.EntityType == "PRODUCT" && x.EntityId == offer.Id);
                    productModel.ProductContentText = content.Text;
                    var now = DateOnly.FromDateTime(DateTime.Now);
                    var offerPriceRels = _offerOfferPriceRelService.Find(x => x.OfferFromId == offerSrel.OfferFromId && x.OfferToId == offerSrel.OfferToId, include: i => i.Include(p => p.OfferPrice).ThenInclude(c => c.OfferPriceDetails.Where(y => y.ValidFrom <= now && y.ValidThru >= now)));
                    foreach (var offerPriceRel in offerPriceRels)
                    {
                        OfferPriceDto ofpDto = offerPriceRel.OfferPrice.ToDto();
                        foreach (var offerPriceDetail in offerPriceRel.OfferPrice.OfferPriceDetails)
                        {
                            OfferPriceDetailDto oFPDDto = offerPriceDetail.ToDto();
                            OfferPriceModel ofp = new OfferPriceModel(ofpDto, oFPDDto);
                            productModel.OfferPrices.Add(ofp);
                        }
                    }

                    var mediaAttachments = _mediaAttachmentService.Find(x => x.EntityType == "PRODUCT" && x.EntityId == offer.Id, include: i => i.Include(p => p.Media));
                    foreach (var mediaAttachment in mediaAttachments)
                    {
                        productModel.Medias.Add(mediaAttachment.Media.ToDto());
                    }

                    var placeOfferRels = _placeOfferRelService.Find(x => x.OfferId == offer.Id, include: i => i.Include(p => p.Place));
                    foreach (var placeOfferRel in placeOfferRels)
                    {
                        PlaceDto placeDto = placeOfferRel.Place.ToDto();
                        PlaceOfferRelModel placeOfferRelModel = new PlaceOfferRelModel(placeDto, placeOfferRel.ToDto());
                        productModel.PlaceOfferRelModels.Add(placeOfferRelModel);
                    }

                    var prodSpecVolumes = _productSpecVolumeService.Find(x => x.ProductSpecId == productModel.ProductSpecId);
                    foreach (var prodSpecVolume in prodSpecVolumes)
                    {
                        productModel.ProductSpecVolumes.Add(prodSpecVolume.ToDto());
                    }

                    products.Add(productModel);
                }

                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }

        [HttpGet("GetProductById/{productId}")]
        public async Task<ActionResult<ProductModel>> GetProductById(int productId)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception("Gnl-001:Input veiables needed");


                ProductModel product = new ProductModel();

                var offer = await _offerService.FindOneAsync(x => x.Id == productId, include: i => i.Include(p => p.ProductSpec));

                ProductModel productModel = new ProductModel();

                productModel.ProductOfferId = offer.Id;
                productModel.ProductOfferCd = offer.OfferCd;
                productModel.ProductOfferDescription = offer.Description;
                productModel.ProductSpecId = offer.ProductSpec.Id;
                productModel.ProductSpecCd = offer.ProductSpec.ProductSpecCd;
                productModel.ProductSpecDescription = offer.ProductSpec.Description;
                productModel.ProductSpecName = offer.ProductSpec.Name;
                productModel.ProductSpecTypeCd = offer.ProductSpec.ProductSpecTypeCd;

                var charSpecs = _offerService.GetAllSpecs("ProductSpec", productModel.ProductSpecId).Where(t => t.CharSpecCd == "STOK_KODU");
                foreach (var charSpec in charSpecs)
                {
                    productModel.ProductStockCode = charSpec.CharSpecValueCd;    
                }

                var proSpecProCatRel = _productCategoryProductSpecRelService.FindOne(x => x.ProductSpecId == productModel.ProductSpecId, include: i => i.Include(p => p.ProductCategory));
                productModel.ProductCategoryId = proSpecProCatRel.ProductCategory.Id;
                productModel.ProductCategoryCd = proSpecProCatRel.ProductCategory.ProductCategoryCd;
                productModel.ProductCategoryName = proSpecProCatRel.ProductCategory.Name;
                productModel.ProductCategoryDescription = proSpecProCatRel.ProductCategory.Description;
                var offerSrel = _offerSrelService.FindOne(x => x.OfferToId == offer.Id, include: i => i.Include(p => p.OfferFrom));
                productModel.ProductId = offerSrel.Id;
                productModel.CampaignOfferId = offerSrel.OfferFrom.Id;
                productModel.CampaignOfferCd = offerSrel.OfferFrom.OfferCd;
                productModel.CampaignOfferTypeCd = offerSrel.OfferFrom.OfferTypeCd;
                productModel.CampaignOfferDescription = offerSrel.OfferFrom.Description;
                productModel.CampaignValidFrom = offerSrel.OfferFrom.ValidFrom;
                productModel.CampaignValidThru = offerSrel.OfferFrom.ValidThru;
                productModel.ProductOfferCd = offer.OfferCd;
                productModel.ProductOfferDescription = offer.Description;
                var content = _contentService.FindOne(x => x.EntityType == "PRODUCT" && x.EntityId == offer.Id);
                productModel.ProductContentText = content.Text;
                var now = DateOnly.FromDateTime(DateTime.Now);
                var offerPriceRels = _offerOfferPriceRelService.Find(x => x.OfferFromId == offerSrel.OfferFromId && x.OfferToId == offerSrel.OfferToId, include: i => i.Include(p => p.OfferPrice).ThenInclude(c => c.OfferPriceDetails.Where(y => y.ValidFrom <= now && y.ValidThru >= now)));
                foreach (var offerPriceRel in offerPriceRels)
                {
                    OfferPriceDto ofpDto = offerPriceRel.OfferPrice.ToDto();
                    foreach (var offerPriceDetail in offerPriceRel.OfferPrice.OfferPriceDetails)
                    {
                        OfferPriceDetailDto oFPDDto = offerPriceDetail.ToDto();
                        OfferPriceModel ofp = new OfferPriceModel(ofpDto, oFPDDto);
                        productModel.OfferPrices.Add(ofp);
                    }
                }

                var mediaAttachments = _mediaAttachmentService.Find(x => x.EntityType == "PRODUCT" && x.EntityId == offer.Id, include: i => i.Include(p => p.Media));
                foreach (var mediaAttachment in mediaAttachments)
                {
                    productModel.Medias.Add(mediaAttachment.Media.ToDto());
                }

                var placeOfferRels = _placeOfferRelService.Find(x => x.OfferId == offer.Id, include: i => i.Include(p => p.Place));
                foreach (var placeOfferRel in placeOfferRels)
                {
                    PlaceDto placeDto = placeOfferRel.Place.ToDto();
                    PlaceOfferRelModel placeOfferRelModel = new PlaceOfferRelModel(placeDto, placeOfferRel.ToDto());
                    productModel.PlaceOfferRelModels.Add(placeOfferRelModel);
                }

                var prodSpecVolumes = _productSpecVolumeService.Find(x => x.ProductSpecId == productModel.ProductSpecId);
                foreach (var prodSpecVolume in prodSpecVolumes)
                {
                    productModel.ProductSpecVolumes.Add(prodSpecVolume.ToDto());
                }

                return Ok(productModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new ErrorResponse("Gnl-002 Unsuccessfully finished"));

            }
        }
    }
}

