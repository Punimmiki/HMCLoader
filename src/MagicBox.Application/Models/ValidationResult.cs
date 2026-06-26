namespace MagicBox.Application.Models;

public record FieldError(string SystemCode, string Message);

public class ValidationResult
{
    public List<FieldError> Errors { get; } = new();
    public bool IsValid => Errors.Count == 0;

    public void Add(string systemCode, string message) => Errors.Add(new FieldError(systemCode, message));
}
