using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemAPI.DTO {
    public class RegisterDto {
        [Required]
        public string Username { get; set; } = "";
        [Required]
        public string Email { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";

    }

    public class LoginDto {
        [Required]
        public string Username { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";
    }

    public class UploadBookDto {
        [Required]
        public string Title { get; set; } = "";
        [Required]
        public string Author { get; set; } = "";
        [Required]
        public string ISBN { get; set; } = "";
        [Required]
        public int CopiesAvailable { get; set; }
    }

    public class UpdateBookDto {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string ISBN { get; set; } = "";
        [Required]
        public int CopiesAvailable { get; set; }
        [Required]
        public int TimesBorrowed { get; set; }
    }
}
