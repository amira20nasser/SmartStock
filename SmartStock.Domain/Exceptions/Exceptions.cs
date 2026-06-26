using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.Exceptions
{
    public sealed class ConflictException(string message)
    : Exception(message);
}
