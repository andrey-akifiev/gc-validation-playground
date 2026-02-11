namespace GcValidationPlayground.Api.Models;

public record ImportResult(
    int AccountsAdded,
    int LocationsAdded,
    string ElapsedTime,
    IReadOnlyList<ValidationError> Errors);
