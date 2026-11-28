using System.Threading.Tasks;
using ECommerce.Service.Dto.Request;
using ECommerce.Service.Dto.Response;

namespace ECommerce.Service.Contracts
{
    public interface IDigitalIdentityService
    {
        /// <summary>
        /// Digital Identity oluşturur (Login/Password, ContactMedium upsert vb.)
        /// TMF894 Digital Identity Management API uyumlu
        /// </summary>
        Task<DigitalIdentityResponse> CreateDigitalIdentityAsync(DigitalIdentityCreateRequest request);
    }
}