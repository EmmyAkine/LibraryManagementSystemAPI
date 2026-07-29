using LibraryManagementSystemAPI.DTO;
using LibraryManagementSystemAPI.Services;
using LibraryManagementSystemAPI.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemAPI.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase {
        private readonly IAuthServices _authServices;

        public AuthController(IAuthServices authServices) {
            _authServices = authServices;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto ) {
            var regReq = await _authServices.RegisterAsync(dto); //Registration Request
            if (regReq.IsSuccess) {
                return Ok(regReq.SuccessMessage);
            }
            return regReq.ErrorType switch {
                ErrorType.Internal => StatusCode(StatusCodes.Status500InternalServerError, regReq.ErrorMessage),
                ErrorType.BadRequest => BadRequest(regReq.Data),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled Service Error!")
            };
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login) {
            var loginReq = await _authServices.LoginAsync(login);
            if (loginReq.IsSuccess) {
                return Ok(loginReq.Data);
            }
            return loginReq.ErrorType switch {
                ErrorType.Unauthorized => Unauthorized(loginReq.ErrorMessage),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled Service Error")
            };
        }

    }
}
