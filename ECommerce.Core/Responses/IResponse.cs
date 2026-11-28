namespace ECommerce.Core.Responses
{
    public interface IResponse
    {
        bool Success { get; }
        string Message { get; }
    }
}