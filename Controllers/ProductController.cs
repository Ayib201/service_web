using Microsoft.AspNetCore.Mvc;
using service_web.Services;
using ServiceReference2;

namespace service_web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductSoapService _service;

        public ProductController(ProductSoapService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var Product = await _service.GetAllProductsAsync();
            return Ok(Product);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var type = await _service.GetProductAsync(id);
            if (type is null) return NotFound();
            return Ok(type);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] productDTO dto)
        {
            var created = await _service.CreateProductAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] productDTO dto)
        {
            if (id != dto.id) return BadRequest("L'id de la route ne correspond pas à l'id du body.");
            var updated = await _service.UpdateProductAsync(dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _service.DeleteProductAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
