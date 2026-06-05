using System;

namespace TBP.Domain.Common;

public enum ErrorType
{
    Failure,
    Unexpected,
    Conflict,
    NotFound,
    Validation,
    Unauthorized,
    Forbidden
}
