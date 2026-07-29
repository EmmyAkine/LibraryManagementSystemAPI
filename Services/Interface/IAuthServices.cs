using LibraryManagementSystemAPI.DTO;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystemAPI.Services.Interface {
    public interface IAuthServices {
        Task<Result> LoginAsync(LoginDto dto);

        Task<Result> RegisterAsync(RegisterDto dto);
    }
}
