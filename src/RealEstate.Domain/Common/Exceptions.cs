using System;
using System.Collections.Generic;

namespace RealEstate.Domain.Common;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

public class ValidationException : Exception
{
    public List<string> Errors { get; } = new();

    public ValidationException(string message) : base(message)
    {
        Errors.Add(message);
    }

    public ValidationException(List<string> errors) : base("Ошибка валидации.")
    {
        Errors = errors;
    }
}
