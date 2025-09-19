using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOTO.Application.Dto
{
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResult<T> Success(T data, string message = "")
        {
            return new ApiResult<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResult<T> Success(string message = "")
        {
            return new ApiResult<T>
            {
                IsSuccess = true,
                Message = message,
               
            };
        }

        public static ApiResult<T> Fail(string message, List<string>? errors = null)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                Message = message,
                Errors = errors
            };
        }

        public static ApiResult<T> Fail(List<string> errors)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                Message = "خطا در انجام عملیات",
                Errors = errors
            };
        }
    }

}
