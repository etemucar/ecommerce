namespace ECommerce.Service.Dto.Response
{
    public record MediaResponse (
        string Id,
        string Name,
        string Description,
        string MimeType,
        string Url        
    )
    {
        public bool IsCreated { get; set; } = false;
        public string Message { get; set; } = string.Empty;

        public MediaResponse() : this("", "", "", "", "") { }
    }
}