namespace dotnet_clean_architecture.Application.Common.Exceptions;

public sealed class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException() : base() { }
}
