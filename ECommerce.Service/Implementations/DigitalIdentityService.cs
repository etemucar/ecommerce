using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Core.Model;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto.Request;
using ECommerce.Service.Dto.Response;
using ECommerce.Service.Contracts;
using ECommerce.Core.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using ECommerce.Core.Converter;
using ECommerce.Service.Dto.Shared;

namespace ECommerce.Service.Implementations
{
    public class DigitalIdentityService : IDigitalIdentityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPartyRoleService _partyRoleService;
        private readonly IContactMediumService _contactMediumService;
        private readonly IApplicationUserService _applicationUserService;

        public DigitalIdentityService(
            IUnitOfWork unitOfWork,
            IPartyRoleService partyRoleService,
            IContactMediumService contactMediumService,
            IApplicationUserService applicationUserService
        )
        {
            _unitOfWork = unitOfWork;
            _partyRoleService = partyRoleService;
            _contactMediumService = contactMediumService;
            _applicationUserService = applicationUserService;
        }

        public async Task<DigitalIdentityResponse> CreateDigitalIdentityAsync(DigitalIdentityCreateRequest request)
        {
            // await using → hata olsa bile otomatik rollback!
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. individualIdentified kontrolü (TM Forum zorunlu)
                if (request.IndividualIdentified == null || 
                    request.IndividualIdentified.PartyOrPartyRole.ReferredType != "Party" || 
                    string.IsNullOrEmpty(request.IndividualIdentified.PartyOrPartyRole.Id))
                {
                    throw new ArgumentException("individualIdentified with Party ID is required.");
                }

                var partyRoleId = StringExtension.ToInt32(request.IndividualIdentified.PartyOrPartyRole.Id);

                // 2. PartyRole + Party dahil getir (service üzerinden – senin eski tarzın)
                var partyRole = await _partyRoleService.FindOneAsync(x => x.Id == partyRoleId)
                    ?? throw new Exception("Party:008:Customer not found");

                var createdUserId = 0;

                // 3. Tüm ContactMedium'ları topla (global + credential içindekiler)
                var allContactMediums = new List<ContactMediumDto>();
                if (request.ContactMedium != null)
                    allContactMediums.AddRange((IEnumerable<ContactMediumDto>)request.ContactMedium);

                foreach (var cred in request.Credential ?? new List<CredentialDto>())
                {
                    if (cred.ContactMedium != null)
                        allContactMediums.AddRange(cred.ContactMedium);
                }

                // 4. ContactMedium upsert (tek metod – duplicate yok)
                foreach (var cm in allContactMediums)
                {
                    await _contactMediumService.UpsertContactMediumAsync(
                        partyId: partyRole.PartyId,
                        medium: cm,
                        isFromCredential: (request.Credential?.Any(c => c.ContactMedium?.Contains(cm) == true) == true));
                }

                // 5. Credential işleme (LoginPasswordCredential)
                foreach (var cred in request.Credential ?? new List<CredentialDto>())
                {
                    if (cred.Type == "LoginPasswordCredential")
                    {
                        if (string.IsNullOrEmpty(cred.Login) || string.IsNullOrEmpty(cred.Password))
                            throw new ArgumentException("Login ve password gereklidir.");

                        createdUserId = await _applicationUserService.CreateFromCredentialAsync(
                            credential: cred,
                            partyRoleId: partyRoleId,
                            organizationId: partyRole.OrganizationId ?? 1);
                    }
                }

                // 6. Tek SaveChanges + Commit
                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return new DigitalIdentityResponse
                {
                    ApplicationUserId = createdUserId,
                    PartyRoleId = partyRoleId,
                    Description = "Digital identity successfully created."
                };
            }
            catch (Exception)
            {
                // await using otomatik rollback yapacak – ekstra kod gerek yok!
                // İstersen logla:
                // _logger.LogError(ex, "CreateDigitalIdentity failed – transaction rolled back");
                throw;
            }
        }
    }
}