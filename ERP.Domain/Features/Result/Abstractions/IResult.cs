using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Features.Result.Abstractions
{
    public interface IResult
    {
        List<Error> Errors { get; }
        bool IsSuccess { get; }


    }

    public interface IResult<TValue>:IResult
    {
        TValue Value { get; }   
    }
}
