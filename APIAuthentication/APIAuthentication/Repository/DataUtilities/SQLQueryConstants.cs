namespace APIAuthentication.Repository.DataUtilities
{
    public class SQLQueryConstants
    {
        #region Staff Query
        public static string AddStaffQuery = @"
            INSERT INTO Staff (Staff_Name, Email, Password, Hashed_Password, Is_Deleted) 
            VALUES (@Staff_Name, @Email, @Password,@Hashed_Password, @Is_Deleted)";

        public static string GetAllStaffQuery=@"
            Select Id,Staff_Name from Staff";
        public static string GetStaffByNameorEmail = @"
            SELECT Id, Staff_Name, Email, Password, Created_Time_Stamp, Updated_Time_Stamp, Is_Deleted 
        FROM Staff 
        WHERE (Staff_Name = @Staff_Name OR Email = @Email) AND Is_Deleted=0";

        public static string GetStaffByLogin=@"
            Select Id,Staff_Name,Email,Password from Staff where Email=@Email and Is_Deleted=0";
        #endregion

        #region Student Queries
        public static string AddStudentQuery =@"
            INSERT INTO Students(Name, Age, PhoneNumber, Course, Email,Staff_Id, Created_Time_Stamp, Updated_Time_Stamp, Is_Deleted)
        VALUES(@Name, @Age, @PhoneNumber, @Course, @Email,@Staff_Id,GETDATE(), GETDATE(), 0)";
        public static string GetStudentByIdQuery= @"
            SELECT Id,Name, Age, PhoneNumber, Course, Email,Staff_Id, Created_Time_Stamp, Updated_Time_Stamp FROM Students
            WHERE Id = @Id AND Is_Deleted = 0";
        public static string GetAllStudentQuery = @"
            SELECT s.Id,s.Name,s.Age,s.PhoneNumber,s.Course,s.Email,s.Staff_Id,s.Created_Time_Stamp,s.Updated_Time_Stamp,
            t.Staff_Name
            FROM Students s
            join Staff t on s.Staff_Id=t.Id
            where s.Is_Deleted=0 and t.IS_Deleted=0 
            order by s.Id asc";
        public static string GetStudentsByStaff = @"
            SELECT s.Id, s.Name, s.Age, s.PhoneNumber, s.Course, s.Email,s.Created_Time_Stamp,s.Updated_Time_Stamp,s.Staff_Id,
        t.Staff_Name
        FROM Students s
        Left join Staff t on s.Staff_Id = t.Id and t.Is_Deleted=0
        WHERE s.Staff_Id=@Staff_Id and s.Is_Deleted = 0";
        
        public static string DeleteStudentQuery=@"
        Update Students 
        set Is_Deleted=1 , Updated_Time_Stamp = GETDATE() where Id=@Id";
        public static string ReassignQuery = @"
        UPDATE S
        SET S.Staff_Id = @newStaff_Id,
        S.Updated_Time_Stamp = GETDATE()
        FROM Students S
        INNER JOIN Staff ST ON S.Staff_Id = ST.Id
        WHERE S.Id = @Student_Id
        AND S.Staff_Id = @Staff_Id
        AND S.Is_Deleted = 0
        AND ST.Is_Deleted = 0";
        public static string FilterStudentsByStaffQuery = @"
            SELECT Id,Name, Age, PhoneNumber, Course, Email,Staff_Id, Created_Time_Stamp, Updated_Time_Stamp
        FROM Students
        WHERE
        Is_Deleted = 0
        AND Staff_Id = @Staff_Id
        AND (@SearchTerm IS NULL OR (
        LOWER(Name) LIKE '%' + LOWER(@SearchTerm) + '%'
        OR LOWER(Course) LIKE '%' + LOWER(@SearchTerm) + '%'
        OR LOWER(Email) LIKE '%' + LOWER(@SearchTerm) + '%'
        ))
        AND (@Age IS NULL OR Age = @Age)
        AND (@CourseFilter IS NULL OR LOWER(Course) LIKE '%' + LOWER(@CourseFilter) + '%')
        ORDER BY
        CASE WHEN @SortBy = 'name' THEN Name END ASC,
        CASE WHEN @SortBy = 'created' THEN Created_Time_Stamp END DESC,
        CASE WHEN @SortBy = 'updated' THEN Updated_Time_Stamp END DESC";

        public static readonly string StudentUpdateQuery = @"
            UPDATE Students
            SET Name = @Name,
                Age = @Age,
                PhoneNumber = @PhoneNumber,
                Course = @Course,
                Email = @Email,
                Updated_Time_Stamp = GETDATE()
            WHERE Id = @Id";
        #endregion
    }
}
