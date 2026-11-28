using ECommerce.Core.Model;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto.Shared;
using ECommerce.Core.Data;
using Newtonsoft.Json.Linq;
using ECommerce.Data;
using ECommerce.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ECommerce.Service.Implementations
{
    public class ContactMediumService : Repository<ContactMedium>, IContactMediumService
    {
        private readonly IUnitOfWork _unitOfWork;


        public ContactMediumService(
            ECommerceDbContext context, IHttpContextAccessor httpContextAccessor,
            ILogger<Repository<ContactMedium>> ilog, ITokenService tokenService,
            IUnitOfWork unitOfWork
        ) : base(context, httpContextAccessor, ilog)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// ContactMedium upsert – DigitalIdentity'de ve başka yerlerde güvenle kullanılır
        /// </summary>
        public async Task UpsertContactMediumAsync(int partyId, ContactMediumDto medium, bool isFromCredential = false)
        {
            if (medium == null) throw new ArgumentNullException(nameof(medium));

            string? phone = null;
            string? email = null;

            // Characteristic'ten değerleri çıkar
            if (medium.Characteristic is JObject jObj)
            {
                if (medium.MediumType == "TelephoneNumber")
                {
                    var areaCode = jObj["areaCode"]?.ToString() ?? "";
                    var localNumber = jObj["phoneNumber"]?.ToString() ?? "";
                    phone = areaCode + localNumber;
                }
                else if (medium.MediumType == "EmailAddress")
                {
                    email = jObj["emailAddress"]?.ToString();
                }
            }

            ContactMedium existing = null;
            if (!string.IsNullOrEmpty(phone))
            {
                existing = await this.FindOneAsync(x => x.PartyId == partyId && x.PhoneNumber == phone);
            }
            else if (!string.IsNullOrEmpty(email))
            {
                existing = await this.FindOneAsync(x => x.PartyId == partyId && x.Email == email);
            }

            int preferredLevel = medium.Preferred || isFromCredential ? 9 : 1;

            if (existing == null)
            {
                if (string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(email))
                    return;

                var newContact = new ContactMedium
                {
                    PartyId = partyId,
                    MediumType = medium.MediumType,
                    PhoneNumber = phone,
                    Email = email,
                    IsPreferred = preferredLevel,
                };

                await this.AddAsync(newContact);
            }
            else
            {
                // Sadece preferred'ı yükselt (indirme yok)
                if (preferredLevel > existing.IsPreferred)
                {
                    existing.IsPreferred = preferredLevel;
                    await this.UpdateAsync(existing);
                }
            }

            // SaveChanges YAPMIYORUZ! DigitalIdentityService yapacak
        }

        // Mevcut metodların (AddAsync, UpdateAsync, FindOneAsync vs.) altına bu metodu ekle
        // Diğer kodlara dokunma, sadece bu yeni Upsert metodunu ekle
    }
}