using System.ComponentModel.DataAnnotations;

namespace APIAuthentication.Models.Staff
{
    public class Staff
    {
        public long Id { get; set; }

        [Required]
        [StringLength(50,ErrorMessage ="Name can't exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name should only contain alphabets")]
        public string Staff_Name { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Email can't exceed 50 characters")]
        [EmailAddress(ErrorMessage ="Invalid email format")]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@(gmail\.com|yahoo\.com|outlook\.com)$",ErrorMessage ="Email should end with gmail.com,yahoo.com or outlook.com")]
        public string Email {  get; set; }

        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':"",.<>/?\\|]).{8,}$",
        ErrorMessage = "Password must include uppercase, lowercase, digit, and special character.")]
        [StringLength(16, ErrorMessage = "Password can't exceed 16 characters")]
        public string Password { get; set; }
        public string? Hashed_Password { get; set; }
        public DateTime? Created_Time_Stamp { get; set; }
        public DateTime? Updated_Time_Stamp { get; set; }
        public bool Is_Deleted { get; set; }=false;
    }
}
