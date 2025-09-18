using LibraryAPI.Answer;
using LibraryAPI.Dtos;
using LibraryAPI.Models;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly Account _account;
        public AuthController( Account account)
        {
            _account = account;
        }
        
        [HttpPost("register")]
        public async Task<ActionResult<AccountInfo>> Register(Register register)
        {
            var account = await _account.Register(register);
            
            if (!string.IsNullOrEmpty(account.Username))
            {
                return Ok(account);
            }

            return BadRequest("Такой Email уже зарегистрирован");

        }
        
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login (Login loginInfo)
        {
            var authAnswer = await _account.Login(loginInfo);
            if (!authAnswer.Success)
            {
                return BadRequest(authAnswer.Massage);
            }
            return Ok(authAnswer.Token);

        }
     
    }
}
