using Egitim.WebApi.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Egitim.WebApi.Data;
using Egitim.WebApi.Entitiy;
using Egitim.WebApi.Services;
using Microsoft.EntityFrameworkCore;



namespace Egitim.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusteriController : ControllerBase
    {
        private readonly IMusteri _musteriServis;
        public MusteriController(IMusteri musteriServis)
        {
            _musteriServis = musteriServis;
        }


        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var musteriler = _musteriServis.GetAll();
            return Ok(musteriler);
        }

        [HttpGet("GetById")]
        public IActionResult Get(int id)
        {
            var musteri = _musteriServis.GetById(id);
            if (musteri == null)
                return NotFound();
            return Ok(musteri);
        }

        [HttpPost("Add")]
        public IActionResult Ekle([FromBody] DALMusteri yenimusteri)
        {
            if (yenimusteri == null)
                return BadRequest();
            _musteriServis.Create(yenimusteri);
            return CreatedAtAction(nameof(Get), new { id = yenimusteri.Id }, yenimusteri);
        }
        [HttpDelete("Delete")]
        public IActionResult Sil(int id)
        {
            var musteri = _musteriServis.GetById(id);

            if (musteri == null)
                return NotFound();

            _musteriServis.Delete(id);
            return NoContent(); // 204
        }
        [HttpPut("Update")]

        public IActionResult Guncelle(int id, [FromBody] DALMusteri musteri)
        {
            var mevcutmusteri = _musteriServis.GetById(id);
            if (musteri == null)
                return NotFound();
            mevcutmusteri.Ad = musteri.Ad;
            mevcutmusteri.Soyad = musteri.Soyad;
            _musteriServis.Update(mevcutmusteri);
            return Ok();

        }

    }


}
