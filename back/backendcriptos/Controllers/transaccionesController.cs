using backendcriptos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Net.Http;
using System.Text.Json;
using System.Transactions;
using backendcriptos.Data;

namespace backendcriptos.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class transaccionesController : Controller
    {

        private readonly HttpClient _httpClient;
        public transaccionesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }


        [HttpGet ("historial")]
        public async Task<IActionResult> Historial()
        {
            List<transacciones> historial = new List<transacciones>();
            using (var _contexto = new AppDBContext())
            {
                historial = _contexto.Transacciones.OrderByDescending(e => e.Fecha).ToList();

            }
            return Ok(historial);
        }

        [HttpPost ("compra")]
        public async Task<IActionResult> CrearCompra(transacciones transaccion)
        {
            if (transaccion == null || transaccion.Cantidad <= 0)
            {
                return BadRequest("Error!");
            }

            transaccion.Accion = "Compra";
            transaccion.Fecha = DateTime.Now;
            using (var _contexto = new AppDBContext())
            {
                var url = $"https://criptoya.com/api/{transaccion.Exchange}/{transaccion.Cripto}/ars/1";
                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(json);
                decimal precio = data.GetProperty("ask").GetDecimal();

                transaccion.Costo = transaccion.Cantidad * precio;
                _contexto.Transacciones.Add(transaccion);
                _contexto.SaveChanges();
            }
            return Ok(transaccion);
        }


        [HttpPost ("venta")]
        public async Task<IActionResult> CrearVenta(transacciones transaccion)
        {
            if (transaccion == null || transaccion.Cantidad <= 0)
            {
                return BadRequest("Error!");
            }

            transaccion.Fecha = DateTime.Now;
            transaccion.Accion = "Venta";
            using (var _contexto = new AppDBContext())
            {
                decimal CriptosC = _contexto.Transacciones.Where(e => e.Cripto == transaccion.Cripto && e.Accion == "Compra").Sum(e => e.Cantidad);
                decimal CriptosV = _contexto.Transacciones.Where(e => e.Cripto == transaccion.Cripto && e.Accion == "Venta").Sum(e => e.Cantidad);

                var CriptosDisp = CriptosC - CriptosV;

                if (transaccion.Cantidad > CriptosDisp)
                {
                    return BadRequest("Criptos insuficientes!");
                }

                var url = $"https://criptoya.com/api/{transaccion.Exchange}/{transaccion.Cripto}/ars/1";
                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(json);
                decimal precio = data.GetProperty("bid").GetDecimal();
                transaccion.Costo = transaccion.Cantidad * precio;

                _contexto.Add(transaccion);
                _contexto.SaveChanges();
            }
            return Ok(transaccion);
        }



        [HttpGet ("detalles/{id}")]
        public IActionResult Detalles(int id)
        {
            using (var _contexto = new AppDBContext())
            {
                var transaccion = _contexto.Transacciones.Where(t => t.Id == id).FirstOrDefault();

                if (transaccion == null)
                {
                    return NotFound("Error al buscar la transaccion");
                }

                return Ok(transaccion);
            }
        }

        [HttpPut ("editar/{id}")]
        public IActionResult Editar(transacciones transaccion)
        {
            using (var _contexto = new AppDBContext())
            {
                _contexto.Update(transaccion);
                _contexto.SaveChanges();
            }
            return Ok(transaccion);
        }


        [HttpDelete ("eliminar/{id}")]
        public IActionResult Delete(int id)
        {
            using (var _contexto = new AppDBContext()) 
            {
                var tarea = _contexto.Transacciones.Where(t => t.Id == id).FirstOrDefault();
                if (tarea == null)
                {
                    return NotFound("Error al intentar borrar!");
                }

                _contexto.Remove(tarea);
                _contexto.SaveChanges();
            }
            return Ok();
        }


        [HttpGet("Billetera")]
        public async Task<IActionResult> Billetera()
        {
            using (var _contexto = new AppDBContext())
            {
                var criptos = _contexto.Transacciones
                    .GroupBy(t => t.Cripto)
                    .Select(t => t.Key)
                    .ToList();

                var ListaCriptos = new List<Billetera>();
                decimal pesos = 0;

                foreach (var item in criptos)
                {
                    decimal CriptosC = _contexto.Transacciones
                        .Where(e => e.Cripto == item && e.Accion == "Compra")
                        .Sum(e => e.Cantidad);

                    decimal CriptosV = _contexto.Transacciones
                        .Where(e => e.Cripto == item && e.Accion == "Venta")
                        .Sum(e => e.Cantidad);

                    var CriptosDisp = CriptosC - CriptosV;

                    string url = $"https://criptoya.com/api/bitso/{item}/ARS/0.1";
                    var response = await _httpClient.GetAsync(url);
                    var json = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<JsonElement>(json);
                    decimal bid = data.GetProperty("bid").GetDecimal();

                    pesos += CriptosDisp * bid;
                    ListaCriptos.Add(new Billetera { Cripto = item, Cantidad = CriptosDisp });
                }

                return Ok(new { Criptos = ListaCriptos, Total = pesos });
            }
        }


    }
}
