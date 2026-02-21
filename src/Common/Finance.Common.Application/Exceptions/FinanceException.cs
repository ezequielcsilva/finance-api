namespace Finance.Common.Application.Exceptions;

public class FinanceException : Exception
{
    public FinanceException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
