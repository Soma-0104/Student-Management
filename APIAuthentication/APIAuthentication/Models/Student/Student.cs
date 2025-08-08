using System.ComponentModel.DataAnnotations;

namespace APIAuthentication.Models.Student
{
    public class Student
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(40, ErrorMessage = "Name can't exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name should only contain alphabets")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@(gmail\.com|yahoo\.com|outlook\.com)$",
            ErrorMessage = "Email must be a valid address ending with gmail.com, yahoo.com, or outlook.com")]
        [StringLength(50, ErrorMessage = "Email can't exceed 50 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 99, ErrorMessage = "Invalid Age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digit number")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [StringLength(40, ErrorMessage = "Course name can't exceed 40 characters")]
        [RegularExpression(@"^[a-zA-Z\s.]+$", ErrorMessage = "Course can only contain letters, spaces, and periods")]
        public string Course { get; set; }

        public long Staff_Id { get; set; }

        public DateTime Created_Time_Stamp { get; set; }

        public DateTime Updated_Time_Stamp { get; set; }  

        public bool Is_Deleted { get; set; } = false; 

        public string? Staff_Name { get; set; }

    }
}
