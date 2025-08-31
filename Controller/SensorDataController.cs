using Microsoft.AspNetCore.Mvc;
using SensorMonitorAPI.Models;

namespace SensorMonitorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorDataController : ControllerBase
    {
        private static List<SensorData> sensores = new List<SensorData>();

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(sensores);
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] SensorData dado)
        {
            dado.Id = sensores.Count + 1;
            dado.DataHora = DateTime.Now;
            sensores.Add(dado);
            return CreatedAtAction(nameof(ObterPorId), new { id = dado.Id }, dado);
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var sensor = sensores.FirstOrDefault(s => s.Id == id);
            if (sensor == null)
                return NotFound();

            return Ok(sensor);
        }
    }
}
