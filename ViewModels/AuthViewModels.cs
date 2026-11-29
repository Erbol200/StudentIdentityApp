using System.ComponentModel.DataAnnotations;
namespace StudentIdentityApp.ViewModels {
    public class RegisterViewModel {
        [Required(ErrorMessage = "Email енгізіңіз"), EmailAddress] public string Email { get; set; } = "";
        [Required(ErrorMessage = "Атыңызды енгізіңіз")] public string FirstName { get; set; } = "";
        [Required(ErrorMessage = "Тегіңізді енгізіңіз")] public string LastName { get; set; } = "";
        [Required(ErrorMessage = "Құпиясөз енгізіңіз"), DataType(DataType.Password)] public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Құпиясөздер сәйкес емес")] public string ConfirmPassword { get; set; } = "";
    }
    public class LoginViewModel {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    }
}
