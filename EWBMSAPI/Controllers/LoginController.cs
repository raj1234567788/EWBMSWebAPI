using EWBMSAPI.Models;
using EWBMSAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EWBMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _service;
        public LoginController(ILoginService loginService) 
        {
            _service = loginService;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginModel model)
        {
            return Ok(await _service.Login(model));
        }
        [HttpGet]
        [Route("GetDara")]
        public async Task<IActionResult> GetDara()
        {
            return Ok("Hi Rajesh Kumar");
        }

        [HttpPost]
        [Route("LoginWeb")]
        public async Task<IActionResult> LoginWeb(LoginModel model)
        {
            return Ok(await _service.LoginWeb(model));
        }
    }
}
