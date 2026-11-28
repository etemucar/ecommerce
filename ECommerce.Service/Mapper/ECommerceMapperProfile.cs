using AutoMapper;
using ECommerce.Core.Converter;
using ECommerce.Core.Model;
using ECommerce.Core.Services;
using ECommerce.Core.Common.Utils;
using ECommerce.Service.Dto;
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Dto.Shared;
using ECommerce.Service.Features.Commands;
using ECommerce.Service.Features.Shared;

namespace ECommerce.Service.Mapper
{
    public class ECommerceMapperProfile : Profile
    {
        public ECommerceMapperProfile()
        {

            CreateMap<AddressDto, Address>().ReverseMap();
            CreateMap<ApplicationUserDto, ApplicationUser>().ReverseMap();
            CreateMap<BusinessInterDto, BusinessInter>().ReverseMap();
            CreateMap<BusinessInterItemDto, BusinessInterItem>().ReverseMap();
            CreateMap<BusinessInterSpecDto, BusinessInterSpec>().ReverseMap();
            CreateMap<BusinessInterItemSpecDto, BusinessInterItemSpec>().ReverseMap();
            CreateMap<CharSpecDto, CharSpec>().ReverseMap();
            CreateMap<CharSpecUseDto, CharSpecUse>().ReverseMap();
            CreateMap<CharSpecValueDto, CharSpecValue>().ReverseMap();
            CreateMap<CharSpecValueUseDto, CharSpecValueUse>().ReverseMap();
            CreateMap<ContentDto, Content>().ReverseMap();
            CreateMap<CustomerOrderDto, CustomerOrder>().ReverseMap();
            CreateMap<CustomerOrderItemDto, CustomerOrderItem>().ReverseMap();
            CreateMap<CustomerOrderShipppingMethodRelDto, CustomerOrderShipppingMethodRel>().ReverseMap();
            CreateMap<IndividualDto, Individual>().ReverseMap();
            CreateMap<InventoryStockDto, InventoryStock>().ReverseMap();
            CreateMap<ItemPriceDto, ItemPrice>().ReverseMap();
            CreateMap<LanguageDto, Language>().ReverseMap();
            CreateMap<LocalizationDto, Localization>().ReverseMap();
            CreateMap<LocalizableFieldsDto, LocalizableFields>().ReverseMap();
            CreateMap<MediaDto, Media>().ReverseMap();
            CreateMap<MediaAttachmentDto, MediaAttachment>().ReverseMap();
            CreateMap<OfferCategoryDto, OfferCategory>().ReverseMap();
            CreateMap<OfferPriceCategoryDto, OfferPriceCategory>().ReverseMap();
            CreateMap<OfferPriceDetailDto, OfferPriceDetail>().ReverseMap();
            CreateMap<OfferOfferPriceRelDto, OfferOfferPriceRel>().ReverseMap();
            CreateMap<OfferPriceDto, OfferPrice>().ReverseMap();
            CreateMap<OfferDto, Offer>().ReverseMap();
            CreateMap<OfferCategoryDto, OfferCategory>().ReverseMap();
            CreateMap<OfferOfferCategoryRelDto, OfferOfferCategoryRel>().ReverseMap();
            CreateMap<OfferSrelDto, OfferSrel>().ReverseMap();
            CreateMap<OrganizationDto, Organization>().ReverseMap();
            CreateMap<OrganizationLanguageRelDto, OrganizationLanguageRel>().ReverseMap();
            CreateMap<PartyDto, Party>().ReverseMap();
            CreateMap<PartyRoleDto, PartyRole>().ReverseMap();
            CreateMap<PartyRoleAccountDto, PartyRoleAccount>().ReverseMap();
            CreateMap<PartyRoleTypeDto, PartyRoleType>().ReverseMap();
            CreateMap<PermissionDto, Permission>().ReverseMap();
            CreateMap<PartyRoleTypePermissionRelDto, PartyRoleTypePermissionRel>().ReverseMap();
            CreateMap<PlaceDto, Place>().ReverseMap();
            CreateMap<PlaceOfferRelDto, PlaceOfferRel>().ReverseMap();
            CreateMap<ProductCatalogDto, ProductCatalog>().ReverseMap();
            CreateMap<ProductCatalogOfferRelDto, ProductCatalogOfferRel>().ReverseMap();
            CreateMap<ProductCategoryDto, ProductCategory>().ReverseMap();
            CreateMap<ProductCategoryProductSpecRelDto, ProductCategoryProductSpecRel>().ReverseMap();
            CreateMap<ProductSpecDto, ProductSpec>().ReverseMap();
            CreateMap<ProductSpecVolumeDto, ProductSpecVolume>().ReverseMap();
            CreateMap<RelatedPartyDto, RelatedParty>().ReverseMap();
            CreateMap<SalesChannelDto, SalesChannel>().ReverseMap();
            CreateMap<ShoppingCartDto, ShoppingCart>().ReverseMap();
            CreateMap<ShoppingCartItemDto, ShoppingCartItem>().ReverseMap();


            CreateMap<CreateProductSpecificationCommand, ProductSpec>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizationId, opt => opt.Ignore())
                .ForMember(dest => dest.ProductSpecCd, opt => opt.MapFrom(src => Utilities.GenerateProductSpecCode(src.Name)))
                .ForMember(dest => dest.ProductNumber, opt => opt.MapFrom(src => src.ProductNumber))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ProductSpecTypeCd, opt => opt.MapFrom(src => "Physical"))
                .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
                .ForMember(dest => dest.IsBundle, opt => opt.MapFrom(src => src.IsBundle ? 1 : 0))
                .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
                .ForMember(dest => dest.AppliedBillingRateSpecId, opt => opt.Ignore());
            
            CreateMap<AttachmentModel, UploadOrGetExistingMediaCommand>()
                .ForMember(dest => dest.FileStream, opt => opt.MapFrom(src => src.FileStream))
                .ForMember(dest => dest.FileName,   opt => opt.MapFrom(src => src.FileName))
                .ForMember(dest => dest.Url,        opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.Name,       opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description,opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.MimeType,   opt => opt.MapFrom(src => src.MimeType));

            CreateMap<CharacteristicModel, AddCharacteristicCommand>()
                .ForMember(dest => dest.CharSpecCategoryCd, opt => opt.MapFrom(src => "ProductSpec"))
                .ForMember(dest => dest.CharSpecTypeCd,     opt => opt.MapFrom(src => "INPUT_BASED"))
                .ForMember(dest => dest.CharSpecCd, opt => opt.MapFrom(src => Utilities.GenerateCharSpecCode(src.Name)))
                .ForMember(dest => dest.CharSpecDataTypeCd, opt => opt.MapFrom(src => Utilities.MapValueTypeToDataType(src.ValueType)))
                .ForMember(dest => dest.Configurable, opt => opt.MapFrom(src => src.Configurable))
                .ForMember(dest => dest.IsUnique,     opt => opt.MapFrom(src => src.IsUnique))
                .ForMember(dest => dest.Name,           opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description,    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.MinCardinality, opt => opt.MapFrom(src => src.MinCardinality))
                .ForMember(dest => dest.MaxCardinality, opt => opt.MapFrom(src => src.MaxCardinality))
                .ForMember(dest => dest.OrganizationId, opt => opt.Ignore());

            CreateMap<CharacteristicValueModel, AddCharacteristicValueCommand>()
                .ForMember(dest => dest.CharSpecId, opt => opt.Ignore())
                .ForMember(dest => dest.IsDefault, opt => opt.MapFrom(src => src.IsDefault))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.ValueType, opt => opt.MapFrom(src => src.ValueType))
                .ForMember(dest => dest.UnitOfMeasure, opt => opt.MapFrom(src => src.UnitOfMeasure))
                .ForMember(dest => dest.ValueFrom, opt => opt.MapFrom(src => src.ValueFrom))
                .ForMember(dest => dest.ValueTo, opt => opt.MapFrom(src => src.ValueTo))
                .ForMember(dest => dest.ValidFor, opt => opt.MapFrom(src => src.ValidFor));

            CreateMap<UploadOrGetExistingMediaCommand, Media>()
                .ForMember(dest => dest.Url, opt => opt.Ignore())            // Cloudinary'den gelecek
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => 
                    !string.IsNullOrWhiteSpace(src.Name) 
                        ? src.Name 
                        : Path.GetFileNameWithoutExtension(src.FileName ?? "unknown")))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.OriginalFileName, opt => opt.MapFrom(src => src.FileName ?? "unknown"))
                .ForMember(dest => dest.Hash, opt => opt.Ignore())
                .ForMember(dest => dest.PHash, opt => opt.Ignore())
                .ForMember(dest => dest.Size, opt => opt.Ignore()) 
                .ForMember(dest => dest.LanguageCd, opt => opt.Ignore());

            CreateMap<AddCharacteristicCommand, CharSpec>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
                .ForMember(dest => dest.CharSpecCd, opt => opt.MapFrom(src => src.CharSpecCd))
                .ForMember(dest => dest.CharSpecCategoryCd, opt => opt.MapFrom(src => src.CharSpecCategoryCd))
                .ForMember(dest => dest.CharSpecDataTypeCd, opt => opt.MapFrom(src => src.CharSpecDataTypeCd))
                .ForMember(dest => dest.CharSpecTypeCd, opt => opt.MapFrom(src => src.CharSpecTypeCd))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Configurable, opt => opt.MapFrom(src => src.Configurable))
                .ForMember(dest => dest.MinCardinality, opt => opt.MapFrom(src => src.MinCardinality))
                .ForMember(dest => dest.MaxCardinality, opt => opt.MapFrom(src => src.MaxCardinality))
                .ForMember(dest => dest.IsUnique, opt => opt.MapFrom(src => src.IsUnique));

            CreateMap<AddCharacteristicValueCommand, CharSpecValue>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CharSpecId, opt => opt.MapFrom(src => src.CharSpecId))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.ValueType, opt => opt.MapFrom(src => src.ValueType))
                .ForMember(dest => dest.UnitOfMeasure, opt => opt.MapFrom(src => src.UnitOfMeasure))
                .ForMember(dest => dest.ValueFrom, opt => opt.MapFrom(src => src.ValueFrom))
                .ForMember(dest => dest.ValueTo, opt => opt.MapFrom(src => src.ValueTo))
                .ForMember(dest => dest.IsDefault, opt => opt.MapFrom(src => src.IsDefault))
                .ForMember(dest => dest.ValidFrom, opt => opt.MapFrom(src => src.ValidFor.StartDate))
                .ForMember(dest => dest.ValidThru, opt => opt.MapFrom(src => src.ValidFor.EndDate));

            CreateMap<ProductSpec, ProductSpecificationResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.ProductSpecCd, opt => opt.MapFrom(src => src.ProductSpecCd))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
                .ForMember(dest => dest.ProductNumber, opt => opt.MapFrom(src => src.ProductNumber))
                .ForMember(dest => dest.IsBundle, opt => opt.MapFrom(src => src.IsBundle))
                .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
                .ForMember(dest => dest.ProductSpecTypeCd, opt => opt.MapFrom(src => src.ProductSpecTypeCd));

            CreateMap<Media, MediaResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.OriginalFileName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.MimeType, opt => opt.MapFrom(src => src.MediaTypeCd))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.IsCreated, opt => opt.Ignore())
                .ForMember(dest => dest.Message, opt => opt.Ignore());

            CreateMap<CreateCredentialCommand, ApplicationUser>()
                .ForMember(dest => dest.EMail, opt => opt.MapFrom(src => src.Login))
                .ForMember(dest => dest.PartyRoleId, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizationId, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => Utilities.GetStatusIdFromState(src.State)));


        }
    }
}