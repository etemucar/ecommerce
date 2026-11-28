namespace ECommerce.Service.Dto.Response
{
    public record ProductSpecificationResponse(
        string Id,
        string ProductSpecCd,
        string Name,
        string? Description,
        string Brand,
        string ProductNumber,
        bool IsBundle,
        string Version,
        string ProductSpecTypeCd,
        DateTime CreatedDate,
        DateTime UpdatedDate);
}