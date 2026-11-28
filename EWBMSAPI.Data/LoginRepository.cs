using Dapper;
using EWBMSAPI.Database;
using EWBMSAPI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EWBMSAPI.Data
{
    public class LoginRepository : ILoginRepository
    {
        private readonly PostgreSqlConnection _db;

        public LoginRepository(PostgreSqlConnection db)
        {
            _db = db;
        }

        public async Task<BaseResponseModel> Login(LoginModel model)
        {
            try
            {
                using var connection = _db.CreateConnection();

                const string query = @"SELECT * FROM fn_user_login(
                @p_usermobile,
                @p_userpass
                );";

                var result = (await connection.QueryAsync<object>(query,
                    new
                    {
                        p_usermobile = model.mobilenumber,
                        p_userpass = model.password
                    })).ToList();

                if (!result.Any())
                {
                    return new BaseResponseModel
                    {
                        IsSuccess = false,
                        Message = "No Record Found",
                        Data = null
                    };
                }

                return new BaseResponseModel
                {
                    IsSuccess = true,
                    Message = "Login successful",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseModel
                {
                    IsSuccess = false,
                    Message = "Something went wrong "+ex.Message,
                    Data = null
                };
            }
        }

    }
}
