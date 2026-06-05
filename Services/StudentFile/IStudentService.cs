using Models.Students;

namespace Services.StudentFile;

public interface IStudentService
{
    void CreateStudent(Student student);
    Student[] GetAllStudents();
    void PrintStudent(Student student);
    Student GetStudentById(Guid studentId);
    void UpdateStudent(Student student);
    void DeleteStudentById(Guid studentId);
}