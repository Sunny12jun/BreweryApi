namespace BreweryApi.Models;

public class OpenBreweryDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }

    public string? Brewery_Type { get; set; }

    public string? Address_1 { get; set; }
    public string? Address_2 { get; set; }
    public string? Address_3 { get; set; }

    public string? City { get; set; }

    public string? State_Province { get; set; }
    public string? Postal_Code { get; set; }
    public string? Country { get; set; }

    public double? Longitude { get; set; }
    public double? Latitude { get; set; }

    public string? Phone { get; set; }
    public string? Website_Url { get; set; }

    public string? State { get; set; }
    public string? Street { get; set; }
}
