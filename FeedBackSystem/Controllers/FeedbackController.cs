using System;
using System.IO; // <-- para Path y FileStream
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // AsNoTracking
using FeedbackSystem.Models;
using FeedbackSystem.Data;

namespace FeedbackSystem.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FeedbackController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context; 
            _env = env;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
          
        // ✅ ÚNICO POST Create (con archivo) + mensajes de éxito/error
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Feedback model, IFormFile? EvidenciaFile)
        {
            // La urgencia la define Admin: quita su validación ANTES de checar ModelState
            ModelState.Remove(nameof(Feedback.NivelUrgencia));

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "❌ Error de validación. Verifica los campos.";
                return View(model);
            }

            // Fechas/estados desde el servidor
            model.FechaSolicitud = DateTime.Now;
            model.Revisado = false;
            model.Completado = false;

            // La urgencia la asigna Admin; no forzar default aquí
            if (string.IsNullOrWhiteSpace(model.NivelUrgencia))
                model.NivelUrgencia = string.Empty;

            // Guardar evidencia si existe
            if (EvidenciaFile != null && EvidenciaFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var safeBase = Path.GetFileNameWithoutExtension(EvidenciaFile.FileName);
                var ext = Path.GetExtension(EvidenciaFile.FileName);
                var fileName = $"{safeBase}_{Guid.NewGuid():N}{ext}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await EvidenciaFile.CopyToAsync(stream);

                model.EvidenciaPath = "/uploads/" + fileName;
            }

            try
            {
                _context.Feedbacks.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "✅ Ticket enviado con éxito. El personal de TI revisará su solicitud en seguida.";
            }
            catch
            {
                TempData["ErrorMessage"] =
                    "❌ Ocurrió un error al enviar el ticket. Intenta nuevamente.";
            }

            // Redirige para evitar reenvío del form y mostrar el mensaje
            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        public IActionResult Admin(string? tipo, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.Feedbacks.AsNoTracking();

            // Filtro por TipoPrincipal o por Tipo (compatibilidad), null-safe
            if (!string.IsNullOrWhiteSpace(tipo))
            {
                var t = tipo.Trim().ToLower();
                query = query.Where(f =>
                    (!string.IsNullOrEmpty(f.TipoPrincipal) && f.TipoPrincipal.ToLower() == t) ||
                    (!string.IsNullOrEmpty(f.Tipo) && f.Tipo.ToLower() == t)
                );
            }

            var totalRegistros = query.Count();

            var feedbacks = query
                .OrderByDescending(f => f.FechaSolicitud)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRegistros / (double)pageSize);
            ViewBag.Tipo = tipo;

            return View(feedbacks);
        }

        [HttpPost]
        public IActionResult MarcarRevisado(int id)
        {
            var feedback = _context.Feedbacks.FirstOrDefault(f => f.Id == id);
            if (feedback != null)
            {
                feedback.Revisado = true;
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Admin));
        }

        [HttpPost]
        public IActionResult MarcarCompletado(int id)
        {
            var ticket = _context.Feedbacks.Find(id);
            if (ticket != null)
            {
                ticket.Completado = true;
                ticket.FechaCompletado = DateTime.Now;
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Admin));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var fb = _context.Feedbacks.FirstOrDefault(x => x.Id == id);
            if (fb == null) return NotFound();
            return View(fb);
        }

        [HttpPost]
        public IActionResult SetUrgencia(int id, string nivel)
        {
            var permitidos = new[] { "Bajo", "Medio", "Alto", "Urgente" };
            if (!permitidos.Contains(nivel))
                return BadRequest("Nivel de urgencia inválido.");

            var t = _context.Feedbacks.Find(id);
            if (t == null) return NotFound();

            t.NivelUrgencia = nivel;
            _context.SaveChanges();

            return RedirectToAction(nameof(Admin));
        }
    }
}
