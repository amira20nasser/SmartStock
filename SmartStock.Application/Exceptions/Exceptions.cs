using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Exceptions
{
    public sealed class ValidationException(string message)
       : Exception(message);

    public sealed class NotFoundException(string message)
    : Exception(message);

    public sealed class UnauthorizedException(string message)
    : Exception(message);

    public sealed class ForbiddenException(string message)
    : Exception(message);
}
