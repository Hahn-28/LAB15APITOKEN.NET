using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LAB15APITOKEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PublicoController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInfoPublica()
        {
            return Ok(new { message = "Este endpoint es público y no requiere token en Swagger." });
        }
    }
}