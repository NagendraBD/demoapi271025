using DemoAPI.Models;

namespace DemoAPI.Repository
{
    public static class StudentRepository
    {
        public static List<Student> Students = new List<Student>(){
                new Student { Id = 1, StudentName = "Nagendra", Age = 24 },
                new Student { Id = 2, StudentName = "Prasad", Age = 25 }
                };
    }
}
