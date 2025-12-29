//Controller ne işe yarar baba?
/*
* Frontend arası köprüdür
* HTTP isteklerini dinler. Örneğin "Biri api/bugs'a istek attı babaa, ne yapam?"
* İş mantığını çalıştırır.
*/

// Bu dosyada ne yapacağız?
/*
1. Dinleyici oluşturacağız.
2. Endpoint tanımlayacağız. (Tüm bugları getir, tek bug getir, yeni bug oluştur,bug güncelle, bug sil)
*/

using Microsoft.AspNetCore.Mvc;
using BugTrackingSystem.API.Entities;

namespace BugTrackingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private static List<Bug> bugs = new List<Bug>
        {
          new Bug { Id = 1, Title = "Login hatası", Description = "Şifre kabul etmiyor", Status = "Open", CreatedDate = DateTime.Now},
          new Bug { Id = 2, Title = "Dashboard yüklenmiyor", Description = "Sayfa Boş", Status = "Open", CreatedDate = DateTime.Now}
        };
        [HttpGet]
        public IActionResult GetAllBugs()
        {
            return Ok(bugs);
        }
        [HttpGet("{id}")]
        public IActionResult GetBugById(int id)
        {
            var bug = bugs.FirstOrDefault(b => b.Id == id);

            if(bug == null)
            {
                return NotFound($"ID {id} olan bug bulunamadı.");
            } 
            return Ok(bug);
        }
        [HttpPost]
        public IActionResult CreateBug(Bug bug)
        {
           bug.Id = bugs.Any() ? bugs.Max(b => b.Id) + 1 : 1; 
           bugs.Add(bug);

           return CreatedAtAction(nameof(GetBugById), new {id = bug.Id}, bug);
        }
    }
    
}
