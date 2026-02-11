using CsvHelper.Configuration.Attributes;

namespace GcValidationPlayground.Api.Models;

public class AccountRow
{
    [Name("AccNumber")]
    public string? AccNumber { get; set; }
    [Name("POLICYTERMNUMBER")]
    public string? PolicyTermNumber { get; set; }
    [Name("EXPOSURETYPECOVERED")]
    public string? ExposureTypeCovered { get; set; }
    [Name("LOB")]
    public string? Lob { get; set; }
    [Name("PolInceptDate")]
    public string? PolInceptDate { get; set; }
    [Name("PolExpireDate")]
    public string? PolExpireDate { get; set; }
    [Name("LayerAttachment")]
    public string? LayerAttachment { get; set; }
    [Name("LayerLimit")]
    public string? LayerLimit { get; set; }
    [Name("PolDed")]
    public string? PolDed { get; set; }
    [Name("CedantName")]
    public string? CedantName { get; set; }
    [Name("PolNumber")]
    public string? PolNumber { get; set; }
    [Name("Perils")]
    public string? Perils { get; set; }
}
