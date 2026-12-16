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

        // GET: /Animais (Acessível para Admin e Cliente)
        public async Task<IActionResult> Index(string? buscaNome, string? filtroEspecie, string? filtroStatus)
        {
            var query = _context.Animais
                .Include(a => a.Ong)
                .AsQueryable();

            // Filtros da tela "Lista de Animais" do protótipo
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

            // Mantém os valores selecionados nos filtros da View
            ViewBag.BuscaNome = buscaNome;
            ViewBag.FiltroEspecie = filtroEspecie;
            ViewBag.FiltroStatus = filtroStatus;

            var listaAnimais = await query.OrderByDescending(a => a.DataCadastro).ToListAsync();
            return View(listaAnimais);
        }

        // GET: /Animais/Create (Somente Admin)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            CarregarDropdownOngs();
            return View(new Animal());
        }

        // POST: /Animais/Create (Somente Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Animal animal)
        {
            if (ModelState.IsValid)
            {
                if (animal.FotoUpload != null)
                {
                    animal.FotoUrl = await SalvarImagemAsync(animal.FotoUpload);
                }

                animal.DataCadastro = DateTime.Now;
                animal.Status = "Disponível";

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

            if (ModelState.IsValid)
            {
                try
                {
                    // Se o admin enviou uma nova foto, substitui a antiga
                    if (animal.FotoUpload != null)
                    {
                        animal.FotoUrl = await SalvarImagemAsync(animal.FotoUpload);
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

        // Método auxiliar para popular o select de ONGs
        private void CarregarDropdownOngs(int? ongSelecionadaId = null)
        {
            var ongs = _context.Ongs.Where(o => o.Ativa).OrderBy(o => o.Nome).ToList();
            ViewBag.Ongs = new SelectList(ongs, "Id", "Nome", ongSelecionadaId);
        }

        // Método auxiliar para salvar o upload da foto em wwwroot/images/uploads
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