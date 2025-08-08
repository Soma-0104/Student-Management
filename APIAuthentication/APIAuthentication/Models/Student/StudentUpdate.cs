using System.ComponentModel.DataAnnotations;

namespace APIAuthentication.Models.Student
{
    public class StudentUpdate
    {
        public long Id { get; set; }
        [StringLength(40, ErrorMessage = "Name can't exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name should only contain alphabets")]
        public string? Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@(gmail\.com|yahoo\.com|outlook\.com)$",
            ErrorMessage = "Email must be a valid address ending with gmail.com, yahoo.com, or outlook.com")]
        [StringLength(50, ErrorMessage = "Email can't exceed 50 characters")]
        public string? Email { get; set; }

        [Range(1, 99, ErrorMessage = "Invalid Age")]
        public int? Age { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; set; }

        [StringLength(40, ErrorMessage = "Course name can't exceed 40 characters")]
        [RegularExpression(@"^[a-zA-Z\s.]+$", ErrorMessage = "Course can only contain letters, spaces, and periods")]
        public string? Course { get; set; }

        public long? Staff_Id { get; set; }
    }
}
