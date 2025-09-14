namespace BO;

[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
                : base(message, innerException) { }
}
[Serializable]
public class BlNotEnughInStock : Exception
{
    public BlNotEnughInStock(string? message) : base(message) { }
    public BlNotEnughInStock(string message, Exception innerException)
                : base(message, innerException) { }
}
