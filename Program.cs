using Models.Students;
using Models.Teachers;
using Services.StudentFile;
using Services.TeacherFile;

ITeacherService teacherService = new TeacherService();
IStudentService studentService = new StudentService(); 

string choice;

do
{
    Console.Clear();
    
    Console.WriteLine("--- School Management Menu ---");
    Console.WriteLine("1. Ustozlar ro'yxatini ko'rish");
    Console.WriteLine("2. Yangi ustoz qo'shish");
    Console.WriteLine("3. Ustozni yangilash");
    Console.WriteLine("4. Ustozni o'chirish");
    Console.WriteLine("5. O'quvchilar ro'yxatini ko'rish");
    Console.WriteLine("6. Yangi o'quvchi qo'shish");
    Console.WriteLine("7. O'quvchini yangilash");
    Console.WriteLine("8. O'quvchini o'chirish");
    Console.WriteLine("0. Chiqish");
    Console.Write("Tanlovingizni kiriting: ");
    
    choice = Console.ReadLine();

    switch (choice)
    {
        case "1": 
            List();
            break;
        case "2":
            New();
            break;
        case "3":
            Update();
            break;
        case "4":
            Delete();
            break;
        case "5":
            Slist();
            break;
        case "6":
            Snew();
            break;
        case "7":
            Supdate();
            break;
        case "8":
            Sdelete();
            break;
        case "0":
            Exit();
            break;
        default:
            Error();
            break;
    }

    void List()
    {
        Teacher[] teachers = teacherService.GetAllTeachers();
        
        Console.WriteLine("\n*** Barcha Ustozlar Ro'yxati ***");
        foreach (var teacher in teachers)
        {
            if (teacher != null)
            {
                teacherService.PrintTeacher(teacher);
            }
        }
        
        Console.WriteLine("\nMenyoga qaytish uchun ixtiyoriy tugmani bosing...");
        Console.ReadKey();
    }

    void New()
    {
        Console.WriteLine("\n*** Yangi ustoz qo'shish ***");
        
        var newTeacher = new Teacher();

        Console.Write("Ismini kiriting: ");
        newTeacher.FirstName = Console.ReadLine();

        Console.Write("Familyasini kiriting: ");
        newTeacher.LastName = Console.ReadLine();

        Console.Write("Manzilini kiriting: ");
        newTeacher.Address = Console.ReadLine();

        teacherService.CreateTeacher(newTeacher);
        
        Console.WriteLine($"\n{newTeacher.FirstName} muvaffaqiyatli qo'shildi!");
        
        Console.WriteLine("\nMenyoga qaytish uchun ixtiyoriy tugmani bosing...");
        Console.ReadKey();
    }

    void Update()
    {
        Console.Write("Teacher Id ni kiriting: ");

        Guid teacherId = Guid.Parse(Console.ReadLine());

        ITeacherService teacherService = new TeacherService();

        Teacher teacher = teacherService.GetTeacherById(teacherId);

        if(teacher is not null)
        {
        teacherService.PrintTeacher(teacher);
        }
        else
        {
            Console.WriteLine("Teacher is not found");
        } 

        if(teacher is not null)
        {
        var updatedTeacher = new Teacher
        {
            Id = teacher.Id,
            FirstName = "Updated",
            LastName = "Updated"
        };

        teacherService.UpdateTeacher(updatedTeacher);
        teacherService.PrintTeacher(teacher);

        }
    }

    void Delete()
    {
        Console.Write("Teacher Id ni kiriting: ");

        Guid teacherId = Guid.Parse(Console.ReadLine());

        ITeacherService teacherService = new TeacherService();

        Teacher teacher = teacherService.GetTeacherById(teacherId);
        
        if(teacher is not null)
        {
            teacherService.DeleteTeacherById(teacherId);

            var maybeTeacher = teacherService.GetTeacherById(teacherId);

        }
        else
        {
            Console.WriteLine("Teacher is not found");
        }
    }

    void Slist()
    {
        Student[] students = studentService.GetAllStudents();
        
        Console.WriteLine("\n*** Barcha O'quvchilar Ro'yxati ***");
        foreach (var student in students)
        {
            if (student != null)
            {
                studentService.PrintStudent(student);
            }
        }
        
        Console.WriteLine("\nMenyoga qaytish uchun ixtiyoriy tugmani bosing...");
        Console.ReadKey();
    }

    void Snew()
    {
        Console.WriteLine("\n*** Yangi o'quvchi qo'shish ***");
        
        var newStudent = new Student();

        Console.Write("Ismini kiriting: ");
        newStudent.FirstName = Console.ReadLine();

        Console.Write("Familyasini kiriting: ");
        newStudent.LastName = Console.ReadLine();

        Console.Write("Manzilini kiriting: ");
        newStudent.Address = Console.ReadLine();

        studentService.CreateStudent(newStudent);
        
        Console.WriteLine($"\n{newStudent.FirstName} muvaffaqiyatli qo'shildi!");
        
        Console.WriteLine("\nMenyoga qaytish uchun ixtiyoriy tugmani bosing...");
        Console.ReadKey();
    }

    void Supdate()
    {
        Console.Write("O'quvchi Id ni kiriting: ");

        Guid studentId = Guid.Parse(Console.ReadLine());

        IStudentService studentService = new StudentService();

        Student student = studentService.GetStudentById(studentId);

        if(student is not null)
        {
        studentService.PrintStudent(student);
        }
        else
        {
            Console.WriteLine("Student is not found");
        } 

        if(student is not null)
        {
        var updatedStudent = new Student
        {
            Id = student.Id,
            FirstName = "Updated",
            LastName = "Updated"
        };

        studentService.UpdateStudent(updatedStudent);
        studentService.PrintStudent(student);

        }
    }

    void Sdelete()
    {
        Console.Write("Student Id ni kiriting: ");

        Guid studentId = Guid.Parse(Console.ReadLine());

        IStudentService studentService = new StudentService();

        Student student = studentService.GetStudentById(studentId);
        
        if(student is not null)
        {
            studentService.DeleteStudentById(studentId);

            var maybeStudent = studentService.GetStudentById(studentId);

        }
        else
        {
            Console.WriteLine("Student is not found");
        }
    }

    void Exit()
    {
        Console.WriteLine("Dastur tugatildi. Sog' bo'ling!");
    }

    void Error()
    {
        Console.WriteLine("Noto'g'ri buyruq kiritdingiz. Davom etish uchun ixtiyoriy tugmani bosing...");
        Console.ReadKey();
    }

} while (choice != "0");