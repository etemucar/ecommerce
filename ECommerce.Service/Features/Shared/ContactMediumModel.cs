using System.ComponentModel.DataAnnotations;

namespace ECommerce.Service.Features.Shared;

public class ContactMediumModel
{
    public bool Preferred { get; set; } = false;

    public string MediumType { get; set; } = null!; // EmailAddress, TelephoneNumber, PostalAddress

    public ContactCharacteristicBase? Characteristic { get; set; }
}

// --------------------- BASE ---------------------
public abstract class ContactCharacteristicBase
{
    public abstract string Type { get; }
}

// --------------------- EMAIL ---------------------
public class EmailCharacteristic : ContactCharacteristicBase
{
    public override string Type => "EmailAddress";

    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;
}

// --------------------- TELEPHONE ---------------------
public class TelephoneCharacteristic : ContactCharacteristicBase
{
    public override string Type => "TelephoneNumber";

    public string PhoneNumber { get; set; } = string.Empty;

    public string? CountryCode { get; set; }

    public string? AreaCode { get; set; }

    public string? LocalNumber { get; set; }
}

// --------------------- POSTAL ADDRESS ---------------------
public class PostalAddressCharacteristic : ContactCharacteristicBase
{
    public override string Type => "PostalAddress";
    public string? Street1 { get; set; }
    public string? Street2 { get; set; }
    public string City { get; set; }
    public string? StateOrProvince { get; set; }
    public string? Postcode { get; set; }
    public string Country { get; set; }
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public int? NeighborhoodId { get; set; }
    public int? ExistingAddressId { get; set; }
}
