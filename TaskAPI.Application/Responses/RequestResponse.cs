using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskAPI.Application.Responses
{
    public class RequestResponse <T>
    {
        public bool Success { get; set; }
        public Error_Codes Code { get; set; } 
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static RequestResponse<T> Ok(T data, string message = "Success", Error_Codes code = Error_Codes.Success)
            => new() { Success = true, Code = code, Message = message, Data = data };

        public static RequestResponse<T> Fail(string message, Error_Codes code = Error_Codes.Updated)
            => new() { Success = false, Code = code, Message = message, Data = default };
    }
}
