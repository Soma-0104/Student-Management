namespace APIAuthentication.Models.Student
{
    public class StudentFilterAndSort
    {
            public long Staff_Id { get; set; }
            public string? SearchTerm { get; set; }
            public int? Age { get; set; }
            public string? CourseFilter { get; set; }           
            public string? SortBy { get; set; } 
    }
}
