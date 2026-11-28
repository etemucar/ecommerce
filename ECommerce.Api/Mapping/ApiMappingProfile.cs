// ECommerce.Api/Mapping/ApiMappingProfile.cs
using AutoMapper;
using ECommerce.Api.Models;
using ECommerce.Api.Models.TMFOpenApi5;
using ECommerce.Api.Models.TMFOpenApi5.Common;
using ECommerce.Service.Dto.Request; 
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Dto.Shared;
using ECommerce.Service.Features.Commands;

namespace ECommerce.Api.Mapping
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            // ======================= CREATE (POST) =======================
            CreateMap<RelatedPartyModel, RelatedPartyDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.PartyOrPartyRole, opt => opt.MapFrom(src => src.PartyOrPartyRole));

            CreateMap<PartyOrPartyRoleModel, PartyOrPartyRoleDto>()
                .ForMember(dest => dest.Id,              opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Type,            opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.ReferredType,    opt => opt.MapFrom(src => src.ReferredType));

            CreateMap<BundledProductSpecificationRefModel, BundledProductSpecificationRefCreateRequest>()
                .ForMember(dest => dest.Id,               opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LifecycleStatus,     opt => opt.MapFrom(src => src.LifecycleStatus));

            CreateMap<AttachmentModel, UploadOrGetExistingMediaCommand>()
                .ForMember(dest => dest.FileStream, opt => opt.Ignore())
                .ForMember(dest => dest.FileName,   opt => opt.Ignore())
                .ForMember(dest => dest.Url,        opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.Name,       opt => opt.MapFrom(src => src.Name ?? src.Description))
                .ForMember(dest => dest.Description,opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.MimeType,   opt => opt.MapFrom(src => src.MimeType))
                .ForMember(dest => dest.CommitNow,  opt => opt.Ignore());

            CreateMap<ProductSpecCharacteristicModel, AddCharacteristicCommand>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.CharSpecDataTypeCd, opt => opt.MapFrom(src => src.ValueType))
                .ForMember(dest => dest.Configurable, opt => opt.MapFrom(src => src.Configurable))
                .ForMember(dest => dest.IsUnique, opt => opt.MapFrom(src => src.IsUnique))
                .ForMember(dest => dest.MinCardinality, opt => opt.MapFrom(src => src.MinCardinality))
                .ForMember(dest => dest.MaxCardinality, opt => opt.MapFrom(src => src.MaxCardinality))
                .ForMember(dest => dest.CharSpecRelationship, opt => opt.MapFrom(src => src.CharSpecRelationship))
                .ForMember(dest => dest.CharacteristicValueSpecification, opt => opt.MapFrom(src => src.CharacteristicValueSpecification))
                .ForMember(dest => dest.CharSpecCategoryCd, opt => opt.MapFrom("ProductSpec"))
                .ForMember(dest => dest.CharSpecTypeCd, opt => opt.MapFrom("INPUT_BASED"))
                .ForMember(dest => dest.OrganizationId, opt => opt.Ignore())
                .ForMember(dest => dest.CharSpecCd, opt => opt.Ignore())
                .ForMember(dest => dest.CommitNow, opt => opt.Ignore());

            CreateMap<CharacteristicValueModel, AddCharacteristicValueCommand>()
                .ForMember(dest => dest.CharSpecId, opt => opt.Ignore())
                .ForMember(dest => dest.IsDefault, opt => opt.MapFrom(src => src.IsDefault))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.ValueType, opt => opt.MapFrom(src => src.ValueType))
                .ForMember(dest => dest.UnitOfMeasure, opt => opt.MapFrom(src => src.UnitOfMeasure))
                .ForMember(dest => dest.ValueFrom, opt => opt.MapFrom(src => src.ValueFrom))
                .ForMember(dest => dest.ValueTo, opt => opt.MapFrom(src => src.ValueTo))
                .ForMember(dest => dest.ValidFor, opt => opt.MapFrom(src => src.ValidFor))
                .ForMember(dest => dest.CommitNow, opt => opt.Ignore());

            CreateMap<ProductSpecificationCreateModel, CreateProductSpecificationCommand>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
                .ForMember(dest => dest.ProductNumber, opt => opt.MapFrom(src => src.ProductNumber))
                .ForMember(dest => dest.IsBundle, opt => opt.MapFrom(src => src.IsBundle))
                .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
                .ForMember(dest => dest.Characteristics, opt => opt.MapFrom(src => src.ProductSpecCharacteristic))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachment))
                .ForMember(dest => dest.BundledProductSpecs, opt => opt.MapFrom(src => src.BundledProductSpecification))
                .ForMember(dest => dest.RelatedParties, opt => opt.MapFrom(src => src.RelatedParty));


            CreateMap<IndividualModel, IndividualCreateRequest>()
                .ForMember(dest => dest.GivenName, opt => opt.MapFrom(src => src.GivenName))
                .ForMember(dest => dest.FamilyName, opt => opt.MapFrom(src => src.FamilyName));

            CreateMap<ContactMediumModel, ContactMediumCreateRequest>()
                .ForMember(dest => dest.Characteristic, opt => opt.MapFrom(src =>
                    src.Characteristic != null 
                        ? ObjectToDictionary(src.Characteristic)
                        : new Dictionary<string, object>()));

            CreateMap<DigitalIdentityModel, DigitalIdentityCreateRequest>()
                .ForMember(d => d.IndividualIdentified, o => o.MapFrom(s => s.IndividualIdentified))
                .ForMember(d => d.Credential, o => o.MapFrom(s => s.Credential))
                .ForMember(d => d.ContactMedium, o => o.MapFrom(s => s.ContactMedium));

            CreateMap<ContactMediumModel, ContactMediumDto>();
            CreateMap<CredentialModel, CredentialDto>();

            CreateMap<ProductSpecificationResponse, ProductSpecificationModel>()
                .ForMember(dest => dest.Id,             opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name,           opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description,    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Brand,          opt => opt.MapFrom(src => src.Brand))
                .ForMember(dest => dest.ProductNumber,  opt => opt.MapFrom(src => src.ProductNumber))
                .ForMember(dest => dest.IsBundle,       opt => opt.MapFrom(src => src.IsBundle))
                .ForMember(dest => dest.Version,        opt => opt.MapFrom(src => src.Version))
                .ForMember(dest => dest.LastUpdate,     opt => opt.MapFrom(src => src.UpdatedDate));
                

            // ======================= UPDATE (PATCH - merge-patch) =======================
            CreateMap<IndividualModel, IndividualUpdateRequest>()
                .ForMember(dest => dest.GivenName, opt => opt.MapFrom(src => src.GivenName))
                .ForMember(dest => dest.FamilyName, opt => opt.MapFrom(src => src.FamilyName));

            CreateMap<ContactMediumModel, ContactMediumUpdateRequest>()
                .ForMember(dest => dest.Characteristic, opt => opt.MapFrom(src =>
                    src.Characteristic != null 
                        ? ObjectToDictionary(src.Characteristic)
                        : new Dictionary<string, object>()));

            CreateMap<IndividualResponse, IndividualModel>()
                .ForMember(dest => dest.GivenName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.FamilyName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => "Individual"))
                .ForMember(dest => dest.BaseType, opt => opt.MapFrom(src => "Party"));

            CreateMap<ContactMediumResponse, ContactMediumModel>();
        }

        // Characteristic → Dictionary<string, object> çevirisi (TM Forum’da dynamic)
        private static Dictionary<string, object> ObjectToDictionary(object obj)
        {
            var dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (obj == null) return dictionary;

            foreach (var prop in obj.GetType().GetProperties())
            {
                var value = prop.GetValue(obj);
                if (value != null)
                {
                    dictionary[prop.Name.FirstCharToLower()] = value;
                }
            }
            return dictionary;
        }
    }


    // String extension (camelCase için)
    internal static class StringExtensions
    {
        public static string FirstCharToLower(this string input)
        {
            return string.IsNullOrEmpty(input) 
                ? input 
                : char.ToLowerInvariant(input[0]) + input.Substring(1);
        }
    }
}