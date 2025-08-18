
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Model;
using WebApplication2.Service;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]

    [ApiController]
    public class AuthController : ControllerBase
    {

        
        private readonly IAuthService _authService;

        public AuthController (IAuthService authService)
        {
            _authService = authService;
        }



        [HttpPost("Register")]

        public async Task<IActionResult> ResultAsync([FromBody] RegisterModel register)

        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService .RegisterAsync(register);

            if (!result.IsAuthenticated)
            { 
            
            return BadRequest(result.Message);
            }
            return Ok (result);

        }

        [HttpPost("Gettoken")]

        public async Task<IActionResult> AuthenticateAsync([FromBody] TokenRequest token)

        { 
        
        
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.AuthenticateAsync(token);

            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }   

            return Ok(result);
        }

    }
}
