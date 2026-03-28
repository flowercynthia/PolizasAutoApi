using Microsoft.AspNetCore.Mvc;
using SegurosApi.Data;
using SegurosApi.Services;


namespace SegurosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogosController : ControllerBase
    {
        private readonly ClienteService _clienteService;
        private readonly CoberturaService _coberturaService;

        public CatalogosController(
         ClienteService clienteService,
         CoberturaService coberturaService)
        {
            _clienteService = clienteService;
            _coberturaService = coberturaService;
        }

        //api/catalogos/clientes
        [HttpGet("clientes")]
        public IActionResult ObtenerClientes()
        {
            try
            {
                var clientes = _clienteService.ObtenerTodos();
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }

        //api/catalogos/coberturas
        [HttpGet("coberturas")]
        public IActionResult ObtenerCoberturas()
        {
            try
            {
                var coberturas = _coberturaService.ObtenerTodas();
                return Ok(coberturas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }
    }
}
