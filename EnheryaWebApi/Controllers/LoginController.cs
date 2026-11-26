using Microsoft.AspNetCore.Mvc;
using EnheryaWebApi.Models;
using BeautyBase;

namespace EnheryaWebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "Login")]
        public LoginInfo Get(string userName, string userPassword)
        {
            var loginInfo = new LoginInfo();    
            var cUser = new CurrentUser();
            try
            {
                
                cUser.Login(userName, userPassword);

                loginInfo = new LoginInfo { userName = "AAA", userPassword = "BBBCCC" };
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                
            }
            return loginInfo;
        }


    }
}
