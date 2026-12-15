using ComputerShopApi.Models;
using ComputerShopApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ComputerShopApi.Controllers
{
    [Route("osystems")]
    [ApiController]
    public class OsystemController : ControllerBase
    {
        public ComputerShopDbContext _context = new ComputerShopDbContext();

        [HttpGet("all")]

        public object GetAll()
        {
            var osystems = _context.Osystems.ToList();

            if (osystems != null)
            {
                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = osystems });
            }
            else if (osystems.Count == 0)
            {
                return StatusCode(404, new { message = "Nincs találat." });
            }
            else
            {
                return StatusCode(400, new { message = "Hiba a lekérdezésben." });
            }
        }

        [HttpGet("byId")]
        public object GetById([FromQuery] Guid id)
        {
            var osystems = _context.Osystems.FirstOrDefault(s => s.Id == id);
            if (osystems != null)
            {
                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = osystems });
            }
            else
            {
                return StatusCode(404, new { message = "Nincs ilyen ID." });
            }
        }

        [HttpPost("newOS")]
        public object NewOS([FromBody] NewOsystemDTO newOsystemDTO)
        {
            var osystem = new Osystem
            {
                Id = Guid.NewGuid(),
                Name = newOsystemDTO.Name,
                Version = newOsystemDTO.Version,
                RegisterTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            if (osystem != null)
            {
                _context.Osystems.Add(osystem);
                _context.SaveChanges();
                return StatusCode(200, new { message = "Sikeres hozzáadás.", result = osystem });
            }
            else
            {
                return StatusCode(400, new { message = "Hiba a hozzáadáskor." });
            }
        }
    }
}
