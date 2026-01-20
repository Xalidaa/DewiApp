using System.ComponentModel.DataAnnotations;

namespace DewiApp.ViewModels
{
    public class RegisterVM
    {
        [MinLength(3)]
        [MaxLength(40)]
        public string FullName { get; set; }

        [MinLength(3)]
        [MaxLength(15)]
        public string UserName { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
