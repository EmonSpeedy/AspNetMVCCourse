namespace StudentPortal.Repository
{
    public class StudentRepository
    {
        private static List<Models.Student> students = new List<Models.Student>
        {
            new Models.Student
            {
                Id = 1,
                Name = "Arafat Hossain",
                Course = "Computer Science",
                Email = "arafat@example.com"
            },
            new Models.Student
            {
                Id = 2,
                Name = "Abdur Megamadov",
                Course = "Mathematics",
                Email = "abdur@example.com"
            },
            new Models.Student
            {
                Id = 3,
                Name = "Khabib NU",
                Course = "Physics",
                Email = "khabib@example.com"
            }
        };

        public static void Update(Models.Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (student != null)
            {
                student.Name = updatedStudent.Name;
                student.Course = updatedStudent.Course;
                student.Email = updatedStudent.Email;
            }
        }

        public static List<Models.Student> GetAll()
        {
            return students;
        }

        public static void Add(Models.Student student)
        {
            student.Id = students.Max(s => s.Id) + 1;
            students.Add(student);
        }
    }
}
