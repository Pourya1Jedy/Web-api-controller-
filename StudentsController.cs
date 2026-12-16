
using Microsoft.AspNetCore.Mvc;

namespace api_controller.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("دریافت اطلاعات با موفقیت انجام شد");
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok("دریافت اطلاعات شماره " + id);
        }

        [HttpPost]
        public IActionResult Create()
        {
            return Ok("اطلاعات جدید ایجاد شد");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id)
        {
            return Ok("اطلاعات شماره " + id + " ویرایش شد");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok("اطلاعات شماره " + id + " حذف شد");
        }
    }
}
