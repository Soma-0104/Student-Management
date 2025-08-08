using APIAuthentication.Core.IRepository;
using APIAuthentication.Models.Student;
using APIAuthentication.Repository.DataUtilities;
using Dapper;
using MathNet.Numerics.Distributions;
using Microsoft.Data.SqlClient;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;

namespace APIAuthentication.Repository
{
    public class StudentRepo : IStudentRepo
    {
        private readonly IDbConnection _db;
        public StudentRepo(IConfiguration configuration)
        {
            _db = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        }
        #region Add Student
        public void AddStudent(Student student)
        {
            _db.Execute(SQLQueryConstants.AddStudentQuery, student);
        }
        #endregion

        #region Delete Student
        public void DeleteStudent(long id)
        {
            _db.Execute(SQLQueryConstants.DeleteStudentQuery, new { Id = id });
        }
        #endregion

        #region Get All Students
        public IEnumerable<Student> GetAllStudents()
        {
            return _db.Query<Student>(SQLQueryConstants.GetAllStudentQuery).ToList();
        }
        #endregion

        #region Get Student By Id
        public Student GetStudentById(long id)
        {
            return _db.QueryFirstOrDefault<Student>(SQLQueryConstants.GetStudentByIdQuery, new {Id = id});
        }
        #endregion
        #region Get Students by Staff
        public IEnumerable<Student> GetStudentsByStaff(long staff_Id)
        {
            return _db.Query<Student>(SQLQueryConstants.GetStudentsByStaff, new { Staff_Id = staff_Id }).ToList();
        }
        #endregion
         #region Update Student
        public void UpdateStudent(StudentUpdate student)
        {
            _db.Execute(SQLQueryConstants.StudentUpdateQuery, student);
        }
        #endregion

        #region Reassign Student
        public void ReassignStudent(ReassignModel reassign)
        {
            _db.Execute(SQLQueryConstants.ReassignQuery,reassign);
        }
        #endregion
        #region Search and Sort
        public IEnumerable<Student> FilterStudentsByStaff(long staff_Id, StudentFilterAndSort filter)
        {
            var parameters = new
            {
                Staff_Id = staff_Id,
                filter.SearchTerm,
                filter.Age,
                filter.CourseFilter,
                filter.SortBy
            };

            return _db.Query<Student>(SQLQueryConstants.FilterStudentsByStaffQuery, parameters);
        }
        #endregion
        #region Export Students
        public byte[] ExportStudentsToExcel()
        {
            //var students = GetAllStudents().ToList();
            //IWorkbook workbook = new XSSFWorkbook(); 
            //ISheet sheet = workbook.CreateSheet("StudentList");

            //IRow headerRow = sheet.CreateRow(0);
            //headerRow.CreateCell(0).SetCellValue("ID");
            //headerRow.CreateCell(1).SetCellValue("Name");
            //headerRow.CreateCell(2).SetCellValue("Email");
            //headerRow.CreateCell(3).SetCellValue("Assigned Staff");

            //for (int i = 0; i < students.Count; i++)
            //{
            //    var row = sheet.CreateRow(i + 1);
            //    row.CreateCell(0).SetCellValue((double)students[i].Id); 
            //    row.CreateCell(1).SetCellValue(students[i].Name);
            //    row.CreateCell(2).SetCellValue(students[i].Email);
            //    row.CreateCell(3).SetCellValue(students[i].Staff_Name);
            //}

            //for (int i = 0; i < 4; i++)
            //    sheet.AutoSizeColumn(i);

            //using var stream = new MemoryStream();
            //workbook.Write(stream);
            //return stream.ToArray();

            var students = GetAllStudents();
            var props = typeof(Student).GetProperties();

            using var stream = new MemoryStream();
            using var writer = new StreamWriter(stream);

            //writer.WriteLine("ID,Name,Email,Age,Phone Number,Course,Created,Updated,AssignedStaff,Assigned Staff Id,Deleted");
            writer.WriteLine(string.Join(',', props.Select(p => p.Name)));
            foreach (var s in students)
            {
                var values = props.Select(p => p.GetValue(s).ToString()?.Replace(",", " "));
                writer.WriteLine(string.Join(",", values));
                //writer.WriteLine($"{s.Id},{s.Name},{s.Email},{s.Age},{s.PhoneNumber},{s.Course},{s.Created_Time_Stamp},{s.Updated_Time_Stamp},{s.Staff_Name},{s.Staff_Id},{s.Is_Deleted}");
            }

            writer.Flush(); 
            return stream.ToArray(); 
        }
        #endregion
    }
}
