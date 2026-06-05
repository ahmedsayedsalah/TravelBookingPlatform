using System;

namespace TBP.Domain.Common.Results;

public interface IResult
{
    bool IsSuccess { get;}
    List<Error>? Errors { get;}
}

public interface IResult<out TValue> : IResult
{
    TValue Value { get;}
}
