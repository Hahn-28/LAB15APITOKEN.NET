using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LAB15APITOKEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAdministradores()
        {
            return Ok(new { message = "Acceso permitido. Eres un administrador.", rol = "admin" });
        }
    }
}