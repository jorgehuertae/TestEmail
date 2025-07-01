using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestEmail.Services;

namespace TestEmail.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController(IEmailService emailService) : ControllerBase
    {
        private readonly IEmailService _emailService = emailService;

        [HttpPost("enviar-correo")]
        public async Task<IActionResult> EnviarCorreo()
        {
            await _emailService.SendEmailAsync("tecnologers@yopmail.com", "Prueba de correo", "<h1>El correo se envio exitosamente</h1>");
            return Ok("Correo enviado");
        }
    }
}