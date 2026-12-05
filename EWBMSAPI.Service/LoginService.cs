using EWBMSAPI.Data;
using EWBMSAPI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EWBMSAPI.Service
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _repo;
        public LoginService(ILoginRepository repo) {
        _repo= repo;
        }
        public async Task<BaseResponseModel> Login(LoginModel model)
        {
            return await _repo.Login(model);
        }

        public async Task<BaseResponseModel> LoginWeb(LoginModel model)
        {
           return await _repo.LoginWeb(model);
        }
    }
}
