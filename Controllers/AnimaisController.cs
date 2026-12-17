using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;

namespace PetMatch.Controllers
{
    [Authorize] // Exige login para acessar qualquer tela de animais
    public class AnimaisController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AnimaisController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Animais (Acessível para Admin e Cliente - Ordenado por Nome)
        //Funcionamento do campo de busca na tela Index onde lista os animais
        public async Task<IActionResult> Index(string? buscaNome, string? filtroEspecie, string? filtroStatus)
        {
            var query = _context.Animais
                .Include(a => a.Ong)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscaNome))
            {
                query = query.Where(a => a.Nome.Contains(buscaNome));
            }

            if (!string.IsNullOrWhiteSpace(filtroEspecie))
            {
                query = query.Where(a => a.Especie == filtroEspecie);
            }

            if (!string.IsNullOrWhiteSpace(filtroStatus))
            {
                query = query.Where(a => a.Status == filtroStatus);
            }

            ViewBag.BuscaNome = buscaNome;
            ViewBag.FiltroEspecie = filtroEspecie;
            ViewBag.FiltroStatus = filtroStatus;

            var listaAnimais = await query.OrderBy(a => a.Nome).ToListAsync();
            return View(listaAnimais);
        }

        // GET: /Animais/Details/5 (Acessível para Admin e Cliente)
        // Funcionamento da tela detalhes do animal
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Ong)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (animal == null) return NotFound();

            return View(animal);
        }

        // GET: /Animais/Create (Somente Admin)
        [Authorize(Roles = "Admin")]// Apartir daqui somente quem loga com adm consegue acessar
        public IActionResult Create()
        {
            CarregarDropdownOngs();
            return View(new Animal { Status = "Disponível" });
        }

        // POST: /Animais/Create (Somente Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Animal animal)
        {
            ModelState.Remove("Ong");

            if (ModelState.IsValid)
            {
                if (animal.FotoUpload != null)
                {
                    animal.FotoUrl = await SalvarImagemAsync(animal.FotoUpload);
                }
                else
                {
                    animal.FotoUrl = ObterFotoPadrao(animal.Especie);
                }

                animal.DataCadastro = DateTime.Now;
                if (string.IsNullOrWhiteSpace(animal.Status))
                {
                    animal.Status = "Disponível";
                }

                _context.Add(animal);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Animal cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            CarregarDropdownOngs(animal.OngId);
            return View(animal);
        }

        // GET: /Animais/Edit/5 (Somente Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais.FindAsync(id);
            if (animal == null) return NotFound();

            CarregarDropdownOngs(animal.OngId);
            return View(animal);
        }

        // POST: /Animais/Edit/5 (Somente Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id) return NotFound();

            ModelState.Remove("Ong");

            if (ModelState.IsValid)
            {
                try
                {
                    if (animal.FotoUpload != null)
                    {
                        animal.FotoUrl = await SalvarImagemAsync(animal.FotoUpload);
                    }
                    else if (string.IsNullOrEmpty(animal.FotoUrl))
                    {
                        animal.FotoUrl = ObterFotoPadrao(animal.Especie);
                    }

                    _context.Update(animal);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Dados do animal atualizados com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Animais.Any(e => e.Id == animal.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            CarregarDropdownOngs(animal.OngId);
            return View(animal);
        }

        // POST: /Animais/Delete/5 (Somente Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var animal = await _context.Animais.FindAsync(id);
            if (animal != null)
            {
                _context.Animais.Remove(animal);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Animal excluído com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        private string? ObterFotoPadrao(string especie)
        {
            return especie switch
            {
                "Cachorro" => "/images/Cachorro.jpg",
                "Gato" => "/images/Gato.jpg",
                _ => null
            };
        }
        // Carrega o dropdown de ONGs em ordem de nome e carrega a lista de ONGs
        private void CarregarDropdownOngs(int? ongSelecionadaId = null)
        {
            var ongs = _context.Ongs.Where(o => o.Ativa).OrderBy(o => o.Nome).ToList();
            ViewBag.Ongs = new SelectList(ongs, "Id", "Nome", ongSelecionadaId);
        }

        private async Task<string> SalvarImagemAsync(IFormFile arquivo)
        {
            string pastaUploads = Path.Combine(_env.WebRootPath, "images", "uploads");
            if (!Directory.Exists(pastaUploads))
            {
                Directory.CreateDirectory(pastaUploads);
            }

            string nomeUnico = Guid.NewGuid().ToString() + Path.GetExtension(arquivo.FileName);
            string caminhoCompleto = Path.Combine(pastaUploads, nomeUnico);

            using (var fileStream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await arquivo.CopyToAsync(fileStream);
            }

            return "/images/uploads/" + nomeUnico;
        }
    }
}