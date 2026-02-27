using System;
using System.Collections.Generic;
using System.Text;

namespace MISA.ASP.Core.DTOs.Responses
{
    public class ServiceResult<T>
    {
        public bool IsSuccess { get; private set; }
        public string? Error { get; private set; }
        public T? Data { get; private set; }

        public static ServiceResult<T> Success(T data)
            => new ServiceResult<T> { IsSuccess = true, Data = data };

        public static ServiceResult<T> Failure(string error)
            => new ServiceResult<T> { IsSuccess = false, Error = error };
    }
}
