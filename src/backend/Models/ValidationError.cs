namespace GcValidationPlayground.Api.Models;

public record ValidationError(int RecordNumber, string Field, string Message);
