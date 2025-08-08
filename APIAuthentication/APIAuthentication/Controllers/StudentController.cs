using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Student;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        #region Add Student
        [HttpPost("addstudent/{staff_Id}")]
        public IActionResult AddStudent(long staff_Id, Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            student.Staff_Id = staff_Id;
            _studentService.AddStudent(student);

            return Ok(new { message = "Student Added Successfully" });
        }
        #endregion
        #region Search And Sort
        [HttpPost("filter/{staff_Id}")]
        public IActionResult FilterStudentsByUser(long staff_Id, [FromBody] StudentFilterAndSort filter)
        {
            var students = _studentService.GetFilteredStudentsByStaff(staff_Id, filter);

            if (!students.Any())
                return NotFound(new { message = "No matching students found." });

            return Ok(students);
        }

        #endregion
        #region Get All Students
        [HttpGet("allStudents")]
        public IActionResult GetAllStudents()
        {
            var students = _studentService.GetAllStudents();
            if (students == null)
                return NotFound(new { message = "No students found." });

            return Ok(students);
        }
        #endregion
        #region export as excel
        [HttpGet("export")]
        public IActionResult Export()
        {
            var fileBytes = _studentService.ExportStudentsToExcel();
            return File(fileBytes,
                "text/csv",
                "StudentList.csv");
        }
        #endregion
        #region Get Student By Id
        [HttpGet("student/{id}")]
        public IActionResult GetStudentById(long id)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
                return NotFound(new { message = "Student not found." });

            return Ok(student);
        }
        #endregion
        #region Get Student By Staff Id
        [HttpGet("staffId/{staff_Id}")]
        public IActionResult GetStudentByStaffId(long staff_Id)
        {
            var students = _studentService.GetStudentsByStaff(staff_Id);
            Console.WriteLine(staff_Id);
            if (!students.Any())
                return NotFound(new { message = "No students found for this staff." });

            return Ok(students);
        }
        #endregion
        #region Update Student
        [HttpPut("update/{id}")]
        public IActionResult UpdateStudent(long id, StudentUpdate updatedStudent)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingStudent = _studentService.GetStudentById(id);
            if (existingStudent == null)
                return NotFound(new { message = "Student not found." });
            updatedStudent.Id = id;
            updatedStudent.Name ??= existingStudent.Name;
            updatedStudent.Email ??= existingStudent.Email;
            updatedStudent.Age ??= existingStudent.Age;
            updatedStudent.PhoneNumber ??= existingStudent.PhoneNumber;
            updatedStudent.Course ??= existingStudent.Course;
            updatedStudent.Staff_Id ??= existingStudent.Staff_Id;


            _studentService.UpdateStudent(updatedStudent);

            return Ok(new { message = "Student updated successfully", updatedStudent.Id, updatedStudent.Name, updatedStudent.Email });
        }
        #endregion

        #region Reassign Student
        [HttpPut("reassign/{id}/{staff_Id}")]
        public IActionResult ReassignStudent(long id, long staff_Id, [FromBody] ReassignModel reassign)
        {
            var existingStudent = _studentService.GetStudentById(id);
            if (existingStudent == null)
                return NotFound(new { message = "Student not found." });
            if (staff_Id != existingStudent.Staff_Id)
            {
                return BadRequest("Current Staff Id must be valid");
            }
            reassign.Student_Id = id;
            reassign.Staff_Id = staff_Id;
            if (staff_Id == reassign.newStaff_Id)
                return BadRequest(new { message = "New staff must be different from current staff." });
            _studentService.ReassignStudent(reassign);

            return Ok(new { message = "Reassigned Successfully" });
        }
        #endregion

        #region Delete Student
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteStudent(long id)
        {
            var existingStudent = _studentService.GetStudentById(id);
            if (existingStudent == null)
                return NotFound(new { message = "Student not found." });
            _studentService.DeleteStudent(id);

            return Ok(new { message = "Student Deleted Successfully" });
        }
        #endregion
    }
}