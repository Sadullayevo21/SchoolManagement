using Models.Teachers;

namespace Services.TeacherFile;

public class TeacherService : ITeacherService
{
    private Teacher[] teachers;   
    private int count = 0;

    public TeacherService()
    {
        teachers = new Teacher[10];

        teachers[0] = new Teacher
        {
            Id = Guid.NewGuid(),
            FirstName = "Azizbek",
            LastName = "Salimov",
            Address = "Toshkent"
        };
        
        teachers[1] = new Teacher
        {
            Id = Guid.Parse("3bc86ae4-c475-4355-9b97-2cd8ed52eece"),
            FirstName = "Nodir",
            LastName = "Odilov",
            Address = "Toshkent"
        };
        
        teachers[2] = new Teacher
        {
            Id = Guid.Parse("95413238-8c7c-413b-83aa-6e513c88b4df"),
            FirstName = "Abror",
            LastName = "Orifov",
            Address = "Toshkent"
        };
    }
    public void CreateTeacher(Teacher teacher)
    {
        if (count > this.teachers.Length - 1)
        {
            Console.WriteLine("Database is full.");
            return;
        }

        this.teachers[count] = teacher;
        count++;
    }

    public Teacher[] GetAllTeachers()
    {
        return this.teachers;
    }

    public void PrintTeacher(Teacher teacher)
    {
        if(teacher is null)
        {
            return;
        }

        Console.WriteLine("==========================");
        Console.WriteLine(
        $"""
        Teacher Info:
            First name: {teacher.FirstName}
            Last name: {teacher.LastName}
            Adress: {teacher.Address}
        """
        );
    }
    
    public void DeleteTeacherById(Guid teacherId)
    {
          for(int i = 0; i < this.teachers.Length; i++)
        {
            if (this.teachers[i]?.Id == teacherId)
            {
                this.teachers[i] = null;
                Console.WriteLine("Teacher is successfully deleted!");
            }
        }

        Console.WriteLine("Teacher is not found!");
    }

        public Teacher GetTeacherById(Guid teacherId)
    {
        foreach(Teacher teacher in this.teachers)
        {
            if (teacher?.Id == teacherId)
            {
                return teacher;
            }
        }

        return null;
    }

        public void UpdateTeacher(Teacher teacher)
    {
        if (teacher is null)
        {
            Console.WriteLine("Teacher is null. Please try with not null teacher!");
            return;
        
        }

        foreach(Teacher storageTeacher in this.teachers)
        {
            if (storageTeacher?.Id == teacher.Id)
            {
                storageTeacher.FirstName = teacher.FirstName;
                storageTeacher.LastName = teacher.LastName;
                storageTeacher.Address = teacher.Address;
                Console.WriteLine("Teacher is successfully updated");
                return;
            }
        }

        Console.WriteLine("Teacher is not found");
    }
}