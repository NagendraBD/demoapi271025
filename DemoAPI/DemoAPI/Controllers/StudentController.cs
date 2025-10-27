using DemoAPI.Models;
using DemoAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Student> Get()
        {
            return StudentRepository.Students;
        }

        [HttpGet]
        [Route("{id:int}")]
        public Student GetId(int id)
        {
            return StudentRepository.Students.Where(n => n.Id == id).FirstOrDefault();
        }

    }

}
