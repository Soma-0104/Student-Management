using APIAuthentication.Models.Student;

namespace APIAuthentication.Core.IRepository
{
    public interface IStudentRepo
    {
        void AddStudent(Student student);

        IEnumerable<Student> GetStudentsByStaff(long staff_Id);
        IEnumerable<Student> GetAllStudents();
        Student GetStudentById(long id);
        void UpdateStudent(StudentUpdate student);
        void DeleteStudent(long id);

        void ReassignStudent(ReassignModel reassign);
        IEnumerable<Student> FilterStudentsByStaff(long staff_Id,StudentFilterAndSort filter);
        byte[] ExportStudentsToExcel();
    }
}
