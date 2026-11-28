using Newtonsoft.Json;

public class DigitalIdentityResponse
{
    public int ApplicationUserId { get; set; }
    public int PartyRoleId { get; set; }
    public string Description { get; set; } = "Digital identity created successfully";
    
}