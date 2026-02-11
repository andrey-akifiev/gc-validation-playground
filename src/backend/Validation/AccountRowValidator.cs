using System.Globalization;
using FluentValidation;
using GcValidationPlayground.Api.Models;

namespace GcValidationPlayground.Api.Validation;

public class AccountRowValidator : AbstractValidator<AccountRow>
{
    private const int MinLength = 3;
    private const int MaxLength = 15;

    public AccountRowValidator()
    {
        RuleFor(x => x.AccNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("AccNumber is required.")
            .NotEmpty().WithMessage("AccNumber cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("AccNumber cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"AccNumber must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"AccNumber must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("AccNumber must contain only digits and letters.");

        RuleFor(x => x.PolicyTermNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("PolicyTermNumber is required.")
            .NotEmpty().WithMessage("PolicyTermNumber cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("PolicyTermNumber cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"PolicyTermNumber must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"PolicyTermNumber must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("PolicyTermNumber must contain only digits and letters.");

        RuleFor(x => x.ExposureTypeCovered)
            .NotNull().WithMessage("ExposureTypeCovered is required.")
            .Must(BePositiveInt).WithMessage("ExposureTypeCovered must be a positive integer.");

        RuleFor(x => x.Lob)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("LOB is required.")
            .NotEmpty().WithMessage("LOB cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("LOB cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"LOB must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"LOB must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("LOB must contain only digits and letters.");

        RuleFor(x => x.PolInceptDate)
            .NotNull().WithMessage("PolInceptDate is required.")
            .NotEmpty().WithMessage("PolInceptDate is required.")
            .Must(BeValidDateTime).WithMessage("PolInceptDate must be a valid DateTime.");

        RuleFor(x => x.PolExpireDate)
            .NotNull().WithMessage("PolExpireDate is required.")
            .NotEmpty().WithMessage("PolExpireDate is required.")
            .Must(BeValidDateTime).WithMessage("PolExpireDate must be a valid DateTime.");

        RuleFor(x => x.LayerAttachment)
            .NotNull().WithMessage("LayerAttachment is required.")
            .Must(BePositiveLong).WithMessage("LayerAttachment must be a positive long.");

        RuleFor(x => x.LayerLimit)
            .NotNull().WithMessage("LayerLimit is required.")
            .Must(BePositiveLong).WithMessage("LayerLimit must be a positive long.");

        RuleFor(x => x.PolDed)
            .NotNull().WithMessage("PolDed is required.")
            .Must(BePositiveLong).WithMessage("PolDed must be a positive long.");

        RuleFor(x => x.CedantName)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("CedantName is required.")
            .NotEmpty().WithMessage("CedantName cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("CedantName cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"CedantName must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"CedantName must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("CedantName must contain only digits and letters.");

        RuleFor(x => x.PolNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("PolNumber is required.")
            .NotEmpty().WithMessage("PolNumber cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("PolNumber cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"PolNumber must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"PolNumber must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("PolNumber must contain only digits and letters.");

        RuleFor(x => x.Perils)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Perils is required.")
            .NotEmpty().WithMessage("Perils cannot be empty.")
            .Must(s => !string.IsNullOrWhiteSpace(s)).WithMessage("Perils cannot be whitespace.")
            .MinimumLength(MinLength).WithMessage($"Perils must be at least {MinLength} characters.")
            .MaximumLength(MaxLength).WithMessage($"Perils must be at most {MaxLength} characters.")
            .Matches("^[a-zA-Z0-9]+$").WithMessage("Perils must contain only digits and letters.");
    }

    private static bool BePositiveInt(string? value) =>
        int.TryParse(value, out var n) && n > 0;

    private static bool BePositiveLong(string? value) =>
        long.TryParse(value, out var n) && n > 0;

    private static bool BeValidDateTime(string? value) =>
        DateTime.TryParseExact(
            value, 
            "M/d/yyyy H:mm", 
            CultureInfo.InvariantCulture, 
            DateTimeStyles.None, 
            out _);
}
