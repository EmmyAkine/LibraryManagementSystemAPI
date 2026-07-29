using LibraryManagementSystemAPI.DTO;
using LibraryManagementSystemAPI.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagementSystemAPI.Services {
    public class AuthServcices : IAuthServices {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _config;

        public AuthServcices(UserManager<IdentityUser> userManager, IConfiguration config) {
            _userManager = userManager;
            _config = config;
        }

        public async Task<Result> LoginAsync(LoginDto dto) {
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password)) {
                return Result.Failure(ErrorType.Unauthorized, errorMsg: "Invalid login credentials");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim> {
               new(ClaimTypes.Name, user.UserName!)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return Result.Success(details: new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        public async Task<Result> RegisterAsync(RegisterDto dto) {
            var user = new IdentityUser { UserName = dto.Username, Email = dto.Email };
            var identityResult = await _userManager.CreateAsync(user, dto.Password);

            if (!identityResult.Succeeded) {
                return Result.Failure(ErrorType.BadRequest, details: identityResult.Errors);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "User");
            if (!roleResult.Succeeded) {
                // Roll back the user creation if role assignment fails
                await _userManager.DeleteAsync(user);
                return Result.Failure(ErrorType.Internal, errorMsg: "User registration failed while assigning role");
            }

            return Result.Success("User registered.");
        }
    }

}
