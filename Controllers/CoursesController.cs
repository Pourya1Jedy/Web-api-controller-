
using Microsoft.AspNetCore.Mvc;
using api_controller.Models;

namespace api_controller.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private static List<Course> courses = new List<Course>
        {
            new Course
            {
                Id = 1,
                Title = "آموزش برنامه نویسی C#",
                Description = "آموزش مقدماتی تا پیشرفته سی شارپ",
                Price = 1500000,
                Duration = 30,
                Level = "Beginner",
                TeacherId = 1
            },
            new Course
            {
                Id = 2,
                Title = "آموزش ASP.NET Core",
                Description = "ساخت وب API با دات نت",
                Price = 2500000,
                Duration = 40,
                Level = "Advanced",
                TeacherId = 2
            }
        };
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(courses);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound("دوره مورد نظر پیدا نشد");

            return Ok(course);
        }
        [HttpPost]
        public IActionResult Create(Course course)
        {
            if (string.IsNullOrWhiteSpace(course.Title))
                return BadRequest("عنوان دوره الزامی است");

            if (course.Price < 0 || course.Duration <= 0)
                return BadRequest("قیمت یا مدت زمان دوره نامعتبر است");

            course.Id = courses.Count == 0
                ? 1
                : courses.Max(c => c.Id) + 1;

            courses.Add(course);

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.Id },
                course
            );
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Course updatedCourse)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound("دوره مورد نظر پیدا نشد");

            if (string.IsNullOrWhiteSpace(updatedCourse.Title))
                return BadRequest("عنوان دوره الزامی است");

            course.Title = updatedCourse.Title;
            course.Description = updatedCourse.Description;
            course.Price = updatedCourse.Price;
            course.Duration = updatedCourse.Duration;
            course.Level = updatedCourse.Level;
            course.TeacherId = updatedCourse.TeacherId;

            return Ok(course);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound("دوره مورد نظر پیدا نشد");

            courses.Remove(course);

            return Ok("دوره با موفقیت حذف شد");
        }
        [HttpGet("search")]
        public IActionResult Search(string title)
        {
            var result = courses
                .Where(c => c.Title.Contains(title))
                .ToList();

            return Ok(result);
        }
        [HttpGet("level/{level}")]
        public IActionResult GetByLevel(string level)
        {
            var result = courses
                .Where(c => c.Level.Equals(
                    level,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }
        [HttpGet("teacher/{teacherId}")]
        public IActionResult GetByTeacher(int teacherId)
        {
            var result = courses
                .Where(c => c.TeacherId == teacherId)
                .ToList();

            return Ok(result);
        }
    }
}
