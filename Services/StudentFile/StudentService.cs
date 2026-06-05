using Models.Students;

namespace Services.StudentFile;

public class StudentService : IStudentService
{
    private Student[] students;   
    private int count = 0;

    public StudentService()
    {
        students = new Student[10];

        students[0] = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = "Omadjon",
            LastName = "Ismoilov",
            Address = "Toshkent"
        };
        
        students[1] = new Student
        {
            Id = Guid.Parse("3dc2988f-4345-4266-88d0-36f9bc121ff0"),
            FirstName = "Akbar",
            LastName = "Aliyev",
            Address = "Toshkent"
        };
        
        students[2] = new Student
        {
            Id = Guid.Parse("a4437ee1-2703-435d-a0ad-ba69c537b6b2"),
            FirstName = "Ahmad",
            LastName = "Inomov",
            Address = "Toshkent"
        };
    }
    public void CreateStudent(Student student)
    {
        if (count > this.students.Length - 1)
        {
            Console.WriteLine("Database is full.");
            return;
        }

        this.students[count] = student;
        count++;
    }

    public Student[] GetAllStudents()
    {
        return this.students;
    }

    public void PrintStudent(Student student)
    {
        if(student is null)
        {
            return;
        }

        Console.WriteLine("==========================");
        Console.WriteLine(
        $"""
        Student Info:
            First name: {student.FirstName}
            Last name: {student.LastName}
            Adress: {student.Address}
        """
        );
    }
    
    public void DeleteStudentById(Guid studentId)
    {
          for(int i = 0; i < this.students.Length; i++)
        {
            if (this.students[i]?.Id == studentId)
            {
                this.students[i] = null;
                Console.WriteLine("Student is successfully deleted!");
            }
        }

        Console.WriteLine("Student is not found!");
    }

        public Student GetStudentById(Guid studentId)
    {
        foreach(Student student in this.students)
        {
            if (student?.Id == studentId)
            {
                return student;
            }
        }

        return null;
    }

        public void UpdateStudent(Student student)
    {
        if (student is null)
        {
            Console.WriteLine("Student is null. Please try with not null student!");
            return;
        
        }

        foreach(Student storageStudent in this.students)
        {
            if (storageStudent?.Id == student.Id)
            {
                storageStudent.FirstName = student.FirstName;
                storageStudent.LastName = student.LastName;
                storageStudent.Address = student.Address;
                Console.WriteLine("Student is successfully updated");
                return;
            }
        }

        Console.WriteLine("Student is not found");
    }
}