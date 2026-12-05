using EWBMSAPI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EWBMSAPI.Data
{
    public interface ILoginRepository
    {
        Task<BaseResponseModel> Login(LoginModel model);
        Task<BaseResponseModel> LoginWeb(LoginModel model);
    }
}
