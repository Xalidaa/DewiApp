using System.ComponentModel.DataAnnotations;

namespace DewiApp.ViewModels
{
    public class LoginVM
    {
        public string UserNameOrEmail { get; set; }


        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsPersisted { get; set; }
    }
}
