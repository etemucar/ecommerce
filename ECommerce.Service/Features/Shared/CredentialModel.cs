
namespace ECommerce.Service.Features.Shared;

public class CredentialModel
{
    public string Type { get; set; }
    public string Id { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    public string State { get; set; } = "pending";
    public string TrustLevel { get; set; } = "low";
    public List<ContactMediumModel> ContactMedium { get; set; }

}