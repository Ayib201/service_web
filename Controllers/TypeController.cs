using Microsoft.AspNetCore.Mvc;
using service_web.Services;
using soap_legacy;

namespace service_web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TypesController : ControllerBase
    {
        private readonly TypeSoapService _service;

        public TypesController(TypeSoapService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _service.GetAllTypesAsync();
            return Ok(types);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var type = await _service.GetTypeAsync(id);
            if (type is null) return NotFound();
            return Ok(type);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] typeDTO dto)
        {
            var created = await _service.CreateTypeAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] typeDTO dto)
        {
            if (id != dto.id) return BadRequest("L'id de la route ne correspond pas à l'id du body.");
            var updated = await _service.UpdateTypeAsync(dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _service.DeleteTypeAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
