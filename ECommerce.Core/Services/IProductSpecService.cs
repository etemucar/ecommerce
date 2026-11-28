namespace ECommerce.Core.Services
{
    public interface IProductSpecService
    {
        string GenerateCode(string name);
        Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default);
    }    
}
