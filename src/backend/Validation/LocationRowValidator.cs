using System.Globalization;
using FluentValidation;
using GcValidationPlayground.Api.Models;

namespace GcValidationPlayground.Api.Validation;

public class LocationRowValidator : AbstractValidator<LocationRow>
{
    private const int AccMinLength = 3;
    private const int AccMaxLength = 15;
    private const double MinLatitude = -90;
    private const double MaxLatitude = 90;
    private const double MinLongitude = -180;
    private const double MaxLongitude = 180;

    public LocationRowValidator()
    {
        RuleFor(x => x.AccNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("AccNumber is required.")
            .NotEmpty().WithMessage("AccNumber cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("AccNumber cannot be whitespace.")
            .MinimumLength(AccMinLength).WithMessage($"AccNumber must be at least {AccMinLength} characters.")
            .MaximumLength(AccMaxLength).WithMessage($"AccNumber must be at most {AccMaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("AccNumber must contain only digits and letters.");

        RuleFor(x => x.LocNumber)
            .NotNull().WithMessage("LocNumber is required.")
            .Must(BePositiveInt).WithMessage("LocNumber must be a positive integer.");

        RuleFor(x => x.StreetAddress)
            .MaximumLength(200).WithMessage("StreetAddress must be at most 200 characters.")
            .When(x => !string.IsNullOrEmpty(x.StreetAddress));

        RuleFor(x => x.City)
            .MaximumLength(15).WithMessage("City must be at most 15 characters.")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.Area)
            .MaximumLength(15).WithMessage("Area must be at most 15 characters.")
            .When(x => !string.IsNullOrEmpty(x.Area));

        RuleFor(x => x.PostalCode)
            .MaximumLength(15).WithMessage("PostalCode must be at most 15 characters.")
            .Matches("^[a-zA-Z0-9]*$").WithMessage("PostalCode must be alphanumeric.")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.CountryCode)
            .MaximumLength(3).WithMessage("CountryCode must be at most 3 characters.")
            .When(x => !string.IsNullOrEmpty(x.CountryCode));

        RuleFor(x => x.Latitude)
            .NotNull().WithMessage("Latitude is required.")
            .Must(BeValidLatitude).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .NotNull().WithMessage("Longitude is required.")
            .Must(BeValidLongitude).WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.NumberOfEmployees)
            .Must(BeNullablePositiveInt).WithMessage("NumberOfEmployees must be null or a positive integer.")
            .When(x => !string.IsNullOrEmpty(x.NumberOfEmployees));

        RuleFor(x => x.AnnualPayroll)
            .Must(BeNullablePositiveDouble).WithMessage("AnnualPayroll must be null or a positive number.")
            .When(x => !string.IsNullOrEmpty(x.AnnualPayroll));

        RuleFor(x => x.MaxNumOfEmployees)
            .Must(BeNullablePositiveInt).WithMessage("MaxNumOfEmployees must be null or a positive integer.")
            .When(x => !string.IsNullOrEmpty(x.MaxNumOfEmployees));
    }

    private static bool BePositiveInt(string? value) =>
        int.TryParse(value, out var n) && n > 0;

    private static bool BeNullablePositiveInt(string? value) =>
        string.IsNullOrWhiteSpace(value) || (int.TryParse(value, out var n) && n > 0);

    private static bool BeNullablePositiveDouble(string? value) =>
        string.IsNullOrWhiteSpace(value) || (double.TryParse(value, out var n) && n > 0);

    private static bool BeValidLatitude(string? value)
    {
        return double
                   .TryParse(
                        value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var d)
                     && d is >= MinLatitude and <= MaxLatitude;
    }
        

    private static bool BeValidLongitude(string? value) =>
        double
            .TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var d)
            && d is >= MinLongitude and <= MaxLongitude;
}
