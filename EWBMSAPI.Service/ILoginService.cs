using EWBMSAPI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EWBMSAPI.Service
{
    public interface ILoginService
    {
        Task<BaseResponseModel> Login(LoginModel model);
        Task<BaseResponseModel> LoginWeb(LoginModel model);
    }
}
