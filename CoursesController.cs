
using Microsoft.AspNetCore.Mvc;

namespace api_controller.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("دریافت لیست محصولات با موفقیت انجام شد");
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok("دریافت محصول شماره " + id);
        }

        [HttpPost]
        public IActionResult Create()
        {
            return Ok("محصول جدید ایجاد شد");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id)
        {
            return Ok("محصول شماره " + id + " ویرایش شد");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok("محصول شماره " + id + " حذف شد");
        }
    }
}
