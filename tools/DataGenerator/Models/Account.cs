namespace GcValidationPlayground.DataGenerator.Models;

public class Account
{
    public string? AccNumber { get; set; }
    // ReSharper disable once InconsistentNaming
    public string? POLICYTERMNUMBER { get; set; }
    // ReSharper disable once InconsistentNaming
    public int? EXPOSURETYPECOVERED { get; set; }
    // ReSharper disable once InconsistentNaming
    public string? LOB { get; set; }
    public DateTime? PolInceptDate { get; set; }
    public DateTime? PolExpireDate { get; set; }
    public long? LayerAttachment { get; set; }
    public long? LayerLimit { get; set; }
    public long? PolDed { get; set; }
    public string? CedantName { get; set; }
    public string? PolNumber { get; set; }
    public string? Perils { get; set; }
}