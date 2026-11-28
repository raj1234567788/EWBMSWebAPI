using System;
using System.Collections.Generic;
using System.Text;

namespace EWBMSAPI.Models
{
    public class BaseResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
