using ECommerce.Core.Converter;
using ECommerce.Core.Model;
using ECommerce.Service.Contracts;


namespace ECommerce.Api.Middleware
{
    public class OrganizationMiddleware
    {
        IOrganizationService _organizationService;
        private readonly RequestDelegate _next;
        private const string ORGANIZATION_HEADER = "X-Organization-Id";

        public OrganizationMiddleware(IOrganizationService organizationService, RequestDelegate next)
        {
            _organizationService = organizationService;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
        {

            Console.WriteLine("OrganizationMiddleware: InvokeAsync called");
            try
            {
                if (context.Request.Headers.TryGetValue(ORGANIZATION_HEADER, out var organizationId))
                {
                    Console.WriteLine($"OrganizationMiddleware: Header found: {organizationId}");
                    int id = StringExtension.ToInt32(organizationId);
                    Organization organization = await _organizationService.FindOneAsync(x => x.Id == id);
                    Console.WriteLine($"organization : {organization.Name}");

                    tenantService.SetOrganizationIds(organization.PartyId, organization.Id);
                }

                // 3. İsteği bir sonraki Middleware'e (Controller'a) ilet
                await _next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OrganizationMiddleware ERROR: {ex.Message}"); // Debug
                throw;
            }
        }

        
    }
}