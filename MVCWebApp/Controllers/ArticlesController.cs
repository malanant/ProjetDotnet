using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCWebApp.Data;
using MVCWebApp.Models;

namespace MVCWebApp.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ArticlesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Articles
        public async Task<IActionResult> Index()
        {
            var articles = await _context.Article
                .AsNoTracking()
                .ToListAsync();

            // Charger les auteurs manquants en une seule requête
            var authorIds = articles.Where(a => !string.IsNullOrEmpty(a.AuteurId))
                                    .Select(a => a.AuteurId!)
                                    .Distinct()
                                    .ToList();

            if (authorIds.Any())
            {
                var users = await _userManager.Users
                    .Where(u => authorIds.Contains(u.Id))
                    .ToListAsync();

                foreach (var article in articles)
                {
                    if (article.Auteur == null && !string.IsNullOrEmpty(article.AuteurId))
                    {
                        article.Auteur = users.FirstOrDefault(u => u.Id == article.AuteurId);
                    }
                }
            }

            return View(articles);
        }

        // GET: Articles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var article = await _context.Article
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (article == null) return NotFound();

            // Si la navigation Auteur n'est pas remplie, la récupérer via UserManager
            if (article.Auteur == null && !string.IsNullOrEmpty(article.AuteurId))
            {
                var user = await _userManager.FindByIdAsync(article.AuteurId);
                if (user != null) article.Auteur = user;
            }

            return View(article);
        }

        // GET: Articles/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Articles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,Titre,Contenu")] Article article)
        {
            if (ModelState.IsValid)
            {
                // Définit l'auteur si l'utilisateur est connecté
                if (User?.Identity?.IsAuthenticated == true)
                {
                    article.AuteurId = _userManager.GetUserId(User);
                }
                article.DatePublication = DateTime.UtcNow;

                _context.Add(article);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }

        // GET: Articles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var article = await _context.Article.FindAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // POST: Articles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Contenu")] Article article)
        {
            if (id != article.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Conserver AuteurId et DatePublication existants côté persistence
                    var existing = await _context.Article.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                    if (existing != null)
                    {
                        article.AuteurId = existing.AuteurId;
                        article.DatePublication = existing.DatePublication;
                    }

                    _context.Update(article);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArticleExists(article.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }

        // GET: Articles/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var article = await _context.Article
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (article == null) return NotFound();

            if (article.Auteur == null && !string.IsNullOrEmpty(article.AuteurId))
            {
                var user = await _userManager.FindByIdAsync(article.AuteurId);
                if (user != null) article.Auteur = user;
            }

            return View(article);
        }

        // POST: Articles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var article = await _context.Article.FindAsync(id);
            if (article != null) _context.Article.Remove(article);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ArticleExists(int id)
        {
            return _context.Article.Any(e => e.Id == id);
        }
    }
}