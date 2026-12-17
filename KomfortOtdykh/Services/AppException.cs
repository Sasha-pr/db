namespace KomfortOtdykh.Services;

public sealed class AppException : Exception
{
    public int Status { get; }

    public AppException(string message, int status = StatusCodes.Status400BadRequest) : base(message)
    {
        Status = status;
    }
}
