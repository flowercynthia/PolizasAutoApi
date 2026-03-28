using Microsoft.AspNetCore.Mvc;
using SegurosApi.DTOs;
using SegurosApi.Services;


namespace SegurosApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PolizasController : ControllerBase
    {
        private readonly PolizaService _service;

        public PolizasController(PolizaService service)
        {
            _service = service;
        }


        //Emision
        [HttpPost("emitir")]
        public IActionResult Emitir([FromBody] EmitirPolizaRequest request)
        {
            try
            {
                var poliza = _service.EmitirPoliza(request);

                return CreatedAtAction(
                    nameof(Obtener),
                    new { id = poliza.Id },
                    new { mensaje = "Póliza emitida correctamente", polizaId = poliza.Id }
                );
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Cliente no existe"))
                    return NotFound(new { mensaje = ex.Message });

                return BadRequest(new { mensaje = ex.Message });
            }
        }

        //Detalle de poliza
        [HttpGet("{id}")]
        public IActionResult Obtener(int id)
        {
            var poliza = _service.ObtenerDetalle(id);

            if (poliza == null)
                return NotFound(new { mensaje = "Póliza no encontrada" });

            return Ok(poliza);
        }

        //Historial
        [HttpGet]
        public IActionResult Listar()
        {
            var polizas = _service.ObtenerTodas();

            if (!polizas.Any())
                return NotFound(new { mensaje = "No hay pólizas registradas" });

            return Ok(polizas);
        }

    }

}
