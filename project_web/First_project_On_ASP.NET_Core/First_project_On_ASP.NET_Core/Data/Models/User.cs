using System.ComponentModel.DataAnnotations;

namespace Shop.Data.Models
{
    public class User
    {
        public int id { get; set; }

        [Required]
        [Display(Name = "Login")]
        public string name { get; set; }

        public string surname { get; set; }

        public string middlename { get; set; }

        public int age { get; set; }

        public string email { get; set; }

        public string phone { get; set; }

        public string login { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string password { get; set; }

        public bool isAdmin { get; set; }
    }
}
