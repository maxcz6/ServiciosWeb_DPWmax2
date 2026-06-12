using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;

namespace ServiciosWeb.S09.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuclesController : ControllerBase
    {
        [HttpGet("tabla-multiplicar/{n}")]
        public IActionResult TablaMultiplicar(int n)
        {
            if (n < 0) return BadRequest(new { resultado = "Número inválido" });
            var tabla = new List<string>();
            for (int i = 1; i <= 10; i++)
            {
                tabla.Add($"{n} x {i} = {n * i}");
            }
            return Ok(new { resultado = $"Tabla del {n}", datos = tabla });
        }

        [HttpGet("sumar-numeros/{n}")]
        public IActionResult SumarNumeros(int n)
        {
            if (n < 1) return BadRequest(new { resultado = "Debe ser >= 1" });
            int suma = 0;
            int i = 1;
            while (i <= n)
            {
                suma += i;
                i++;
            }
            return Ok(new { resultado = $"Suma de 1 a {n} = {suma}" });
        }

        [HttpGet("numeros-pares/{max}")]
        public IActionResult NumerosPares(int max)
        {
            if (max < 2) return BadRequest(new { resultado = "Valor debe ser >= 2" });
            var pares = new List<int>();
            for (int i = 2; i <= max; i += 2)
            {
                pares.Add(i);
            }
            return Ok(new { resultado = string.Join(",", pares) });
        }

        [HttpGet("factorial/{n}")]
        public IActionResult Factorial(int n)
        {
            if (n < 0) return BadRequest(new { resultado = "Número inválido" });
            BigInteger fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            return Ok(new { resultado = $"{n}! = {fact}" });
        }

        [HttpGet("validar-acceso/{usuario}/{clave}")]
        public IActionResult ValidarAcceso(string usuario, string clave)
        {
            var credenciales = new List<(string user, string pass)>
            {
                ("admin", "123"),
                ("user", "abc"),
                ("guest", "000")
            };

            foreach (var c in credenciales)
            {
                if (c.user == usuario && c.pass == clave)
                    return Ok(new { resultado = "Acceso concedido" });
            }

            return Unauthorized(new { resultado = "Acceso denegado" });
        }

        [HttpGet("lista-productos")]
        public IActionResult ListaProductos()
        {
            var productos = new List<string>
            {
                "Laptop",
                "Mouse",
                "Teclado",
                "Monitor",
                "Impresora"
            };

            var lista = new List<object>();
            foreach (var p in productos)
            {
                lista.Add(new { nombre = p });
            }

            return Ok(new { resultado = "Lista de productos", datos = lista });
        }

        [HttpGet("fibonacci/{terms}")]
        public IActionResult Fibonacci(int terms)
        {
            if (terms < 1) return BadRequest(new { resultado = "Debe pedir al menos 1 término" });
            // Evitar respuestas excesivamente grandes: devolver como máximo los primeros 100 términos
            const int MaxTerms = 100;
            int requested = terms;
            if (terms > MaxTerms) terms = MaxTerms;

            var serie = new List<BigInteger>();
            int i = 0;
            do
            {
                if (i == 0) serie.Add(0);
                else if (i == 1) serie.Add(1);
                else serie.Add(serie[i - 1] + serie[i - 2]);
                i++;
            } while (i < terms);

            // Convertir a strings para serializar correctamente en JSON y evitar [object Object]
            var serieStr = serie.Select(x => x.ToString()).ToList();

            var mensaje = requested > MaxTerms
                ? $"Serie Fibonacci ({terms} terminos) - mostrando los primeros {MaxTerms} de {requested}" 
                : $"Serie Fibonacci ({terms} terminos)";

            return Ok(new { resultado = mensaje, datos = serieStr });
        }
    }
}
