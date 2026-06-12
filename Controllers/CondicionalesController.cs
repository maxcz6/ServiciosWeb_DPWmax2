using Microsoft.AspNetCore.Mvc;

namespace ServiciosWeb.S09.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CondicionalesController : ControllerBase
    {
        [HttpGet("clasificar-edad/{edad}")]
        public IActionResult ClasificarEdad(int edad)
        {
            if (edad < 0) return BadRequest(new { resultado = "Edad inválida" });
            if (edad < 18) return Ok(new { resultado = "Eres un menor de edad" });
            else if (edad == 18) return Ok(new { resultado = "Tienes 18 años - Mayor de edad" });
            else return Ok(new { resultado = "Eres un adulto" });
        }

        [HttpGet("validar-acceso/{usuario}/{clave}")]
        public IActionResult ValidarAcceso(string usuario, string clave)
        {
            if (usuario == "admin" && clave == "123")
                return Ok(new { resultado = "Acceso concedido - Administrador" });

            if (usuario == "vip" && clave == "1000")
                return Ok(new { resultado = "Acceso concedido - VIP" });

            return Unauthorized(new { resultado = "Acceso denegado" });
        }

        [HttpGet("calcular-descuento/{tipo}/{monto:double}")]
        public IActionResult CalcularDescuento(string tipo, double monto)
        {
            double total;
            switch (tipo.ToLower())
            {
                case "vip":
                    total = monto * 0.8; // 20% off
                    break;
                case "promo":
                    total = monto * 0.9; // 10% off
                    break;
                default:
                    total = monto; // no discount
                    break;
            }

            return Ok(new { resultado = $"Total a pagar: S/. {total:0.00}" });
        }

        [HttpGet("dia-semana/{numero}")]
        public IActionResult DiaSemana(int numero)
        {
            string? dia = numero switch
            {
                1 => "Lunes",
                2 => "Martes",
                3 => "Miércoles",
                4 => "Jueves",
                5 => "Viernes",
                6 => "Sábado",
                7 => "Domingo",
                _ => null
            };

            if (dia == null) return BadRequest(new { resultado = "Número inválido" });
            return Ok(new { resultado = dia });
        }
    }
}
