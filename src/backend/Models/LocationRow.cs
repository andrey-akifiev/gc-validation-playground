using CsvHelper.Configuration.Attributes;

namespace GcValidationPlayground.Api.Models;

public class LocationRow
{
    [Name("AccNumber")]
    public string? AccNumber { get; set; }
    [Name("LocNumber")]
    public string? LocNumber { get; set; }
    [Name("StreetAddress")]
    public string? StreetAddress { get; set; }
    [Name("City")]
    public string? City { get; set; }
    [Name("Area")]
    public string? Area { get; set; }
    [Name("PostalCode")]
    public string? PostalCode { get; set; }
    [Name("CountryCode")]
    public string? CountryCode { get; set; }
    [Name("Latitude")]
    public string? Latitude { get; set; }
    [Name("Longitude")]
    public string? Longitude { get; set; }
    [Name("NumberOfEmployees")]
    public string? NumberOfEmployees { get; set; }
    [Name("AnnualPayroll")]
    public string? AnnualPayroll { get; set; }
    [Name("MaxNumOfEmployees")]
    public string? MaxNumOfEmployees { get; set; }
}
