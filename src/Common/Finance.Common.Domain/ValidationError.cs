namespace Finance.Common.Domain;

public record ValidationError : Error
{
    public ValidationError(string code, string description, Dictionary<string, string[]> errors)
        : base(code, description, ErrorType.Validation)
    {
        Errors = errors;
    }

    public Dictionary<string, string[]> Errors { get; }
}
