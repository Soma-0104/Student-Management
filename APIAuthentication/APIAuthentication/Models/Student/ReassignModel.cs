using System.ComponentModel.DataAnnotations;

namespace APIAuthentication.Models.Student
{
    public class ReassignModel
    {
        [Required]
        public long Student_Id { get; set; }

        [Required]
        public long Staff_Id { get; set; }

        [Required]
        public long newStaff_Id { get; set; }
    }
}
