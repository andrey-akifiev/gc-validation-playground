namespace GcValidationPlayground.Api.Entities;

public class Account
{
    public string AccNumber { get; set; } = null!;
    public string PolicyTermNumber { get; set; } = null!;
    public int ExposureTypeCovered { get; set; }
    public string Lob { get; set; } = null!;
    public DateTime PolInceptDate { get; set; }
    public DateTime PolExpireDate { get; set; }
    public long LayerAttachment { get; set; }
    public long LayerLimit { get; set; }
    public long PolDed { get; set; }
    public string CedantName { get; set; } = null!;
    public string PolNumber { get; set; } = null!;
    public string Perils { get; set; } = null!;
}
