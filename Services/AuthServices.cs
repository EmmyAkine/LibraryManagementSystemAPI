using LibraryManagementSystemAPI.DTO;
using LibraryManagementSystemAPI.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagementSystemAPI.Services {
    public class AuthServices : IAuthServices {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthServices> _logger;

        public AuthServices(UserManager<IdentityUser> userManager, IConfiguration config, ILogger<AuthServices> logger) {
            _userManager = userManager;
            _config = config;
            _logger = logger;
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

            IdentityResult identityResult;
            try {
                identityResult = await _userManager.CreateAsync(user, dto.Password);
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Cannot register user, CreateAsync failed for {Username}", dto.Username);
                return Result.Failure(ErrorType.Internal, errorMsg: "User registration failed while creating user");
            }

            if (!identityResult.Succeeded) {
                return Result.Failure(ErrorType.BadRequest, details: identityResult.Errors);
            }
            try {
                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (roleResult.Succeeded) {
                    return Result.Success("User registered.");
                }
            }
            catch (Exception ex){
                _logger.LogError(ex, "Cannot register user because Role assignment failed for {UserId}", user.Id);
            }
            await _userManager.DeleteAsync(user);
            return Result.Failure(ErrorType.Internal, errorMsg: "User registration failed while assigning role");

        }
    }

}
