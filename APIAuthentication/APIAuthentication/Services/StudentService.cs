using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Student;
using OfficeOpenXml;
using static APIAuthentication.Models.Student.StudentFilterAndSort;

namespace APIAuthentication.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepo _studentRepo;

        public StudentService(IStudentRepo studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public void AddStudent(Student student)
        {
            _studentRepo.AddStudent(student);
        }

        public void DeleteStudent(long id)
        {
            _studentRepo.DeleteStudent(id);
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _studentRepo.GetAllStudents();
        }

        public Student GetStudentById(long id)
        {
            return _studentRepo.GetStudentById(id);
        }

        public IEnumerable<Student> GetStudentsByStaff(long staff_Id)
        {
            Console.WriteLine(staff_Id);
            return _studentRepo.GetStudentsByStaff(staff_Id);
        }

        public void ReassignStudent(ReassignModel reassign)
        {
            _studentRepo.ReassignStudent(reassign);
        }

        public void UpdateStudent(StudentUpdate student)
        {
            _studentRepo.UpdateStudent(student);
        }
        public IEnumerable<Student> GetFilteredStudentsByStaff(long staff_Id, StudentFilterAndSort filter)
        {
            return _studentRepo.FilterStudentsByStaff(staff_Id, filter);
        }
        public byte[] ExportStudentsToExcel()
        {
            return _studentRepo.ExportStudentsToExcel();
        }

    }
}
