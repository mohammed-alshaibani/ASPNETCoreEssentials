using g13lec3.Models;
using Microsoft.AspNetCore.Mvc;

namespace g13lec3.Controllers
{
    public class StudentController : Controller
    {
       
        public IActionResult Index(string name ="defult")
        {
            ViewData["name"] = name;

            Student s1 = new Student{Id = 1,Name = "Mohammed",Age = 34};
            Student s2 = new Student{Id = 2,Name = "22222222",Age = 34};
            Student s3 = new Student{Id = 3,Name = "3333333",Age = 34};

            List<Student> studentList = new List<Student>();
            studentList.Add(s1);
            studentList.Add(s2);
            studentList.Add(s3);
            return View(studentList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            else
            {
                // dbcontext.Student.Add(student);
            }
            return View();
        }
    }
}
