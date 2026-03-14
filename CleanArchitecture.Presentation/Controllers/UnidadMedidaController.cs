using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnidadMedidaController : ControllerBase
    {
        private readonly IUnidadMedidaServices _unidadMedidaServices;

        public UnidadMedidaController(IUnidadMedidaServices unidadMedidaServices)
        {
            _unidadMedidaServices = unidadMedidaServices;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var unidades = _unidadMedidaServices.GetAll();
            return Ok(unidades);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var unidad = _unidadMedidaServices.GetById(id);
            if (unidad == null)
                return NotFound();

            return Ok(unidad);
        }

        [HttpPost]
        public IActionResult Create([FromBody] UnidadMedidaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) || string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest("Codigo y Nombre son obligatorios");

            var creado = _unidadMedidaServices.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UnidadMedidaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) || string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest("Codigo y Nombre son obligatorios");

            var existe = _unidadMedidaServices.GetById(id);
            if (existe == null)
                return NotFound();

            _unidadMedidaServices.Update(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var existe = _unidadMedidaServices.GetById(id);
            if (existe == null)
                return NotFound();

            _unidadMedidaServices.Delete(id);
            return NoContent();
        }
    }
}
