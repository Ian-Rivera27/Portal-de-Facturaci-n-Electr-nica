using System.ComponentModel.DataAnnotations;

namespace AkFacturacionAPI.DTOs
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
    public class UserDTO
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string APaterno { get; set; }
        [Required]
        public string AMaterno { get; set; }
        [Required]
        public string Area { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Numero { get; set; }
        [Required]
        public int TipoUsuario { get; set; }
    }
    public class UserRegisterDTO
    {
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string APaterno { get; set; }
        [Required]
        public string AMaterno { get; set; }
        [Required]
        public string Area { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
        [Required]
        public string Numero { get; set; }
        [Required]
        public int TipoUsuario { get; set; }
    }
    public class UserSession
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public UserSession(string id, string name, string email, string role)
        {
            Id = id;
            Name = name;
            Email = email;
            Role = role;
        }
    }
    
    public class UserUpdateDTO
    {
        public string Nombre { get; set; }
        public string APaterno { get; set; }
        public string AMaterno { get; set; }
        public string Area { get; set; }
        public string Correo { get; set; }
        public int TipoUsuario { get; set; }
        public string Numero { get; set; }
    }
    
    public class PasswordRecoveryRequestDTO
    {
        public string Email { get; set; }
    }
    public class ChangePasswordDTO
    {
        public int UserId { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
    }
}