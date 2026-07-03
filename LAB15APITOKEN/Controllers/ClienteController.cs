using LAB15APITOKEN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LAB15APITOKEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        [HttpGet("todos")]
        [Authorize]
        public IActionResult GetClientesGenerico()
        {
            return Ok(new { message = "Acceso válido con token genérico." });
        }

        [HttpGet("vendedores")]
        [Authorize(Roles = "vendedor")]
        public IActionResult GetClientesVendedor([FromServices] VendedorService vendedorService)
        {
            var productos = vendedorService.ObtenerProductosDelVendedor();
            return Ok(new 
            { 
                message = "Acceso permitido. Eres un vendedor.",
                productos = productos
            });
        }
    }
}