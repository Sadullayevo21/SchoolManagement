using Models.Teachers;

namespace Services.TeacherFile;

public interface ITeacherService
{
    void CreateTeacher(Teacher teacher);
    Teacher[] GetAllTeachers();
    void PrintTeacher(Teacher teacher);
    Teacher GetTeacherById(Guid teacherId);
    void UpdateTeacher(Teacher teacher);
    void DeleteTeacherById(Guid teacherId);
}