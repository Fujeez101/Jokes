using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDayJokesApp.Data;
using ToDayJokesApp.Models;

namespace ToDayJokesApp.Controllers
{
    public class JokesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JokesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض كل النكت
        public async Task<IActionResult> Index()
        {
            var jokes = await _context.Jokes.ToListAsync();
            return View("Index", jokes);
        }

        // Like
        [HttpPost]
        public async Task<IActionResult> Like(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);

            if (joke != null)
            {
                joke.Likes++;
                _context.Update(joke);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // --- ميزة البحث ---

        // 1. الميثود الناقصة التي تعرض صفحة البحث (الـ Form)
        public IActionResult ShowSearchForm()
        {
            return View();
        }

        // 2. ميثود معالجة نتائج البحث
        public async Task<IActionResult> ShowSearchResults(string SearchPhrase)
        {
            if (string.IsNullOrEmpty(SearchPhrase))
            {
                return RedirectToAction(nameof(Index));
            }

            var results = await _context.Jokes
                .Where(j => j.JokeQuestion.ToLower().Contains(SearchPhrase.ToLower()))
                .ToListAsync();

            return View("Index", results);
        }

        // --- باقي العمليات ---

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Jokes
                .Include(j => j.Comments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (joke == null) return NotFound();

            return View(joke);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int jokeId, string content)
        {
            if (!string.IsNullOrEmpty(content))
            {
                var comment = new Comment
                {
                    JokeId = jokeId,
                    Content = content
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = jokeId });
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Joke joke)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joke);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joke);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Jokes.FindAsync(id);
            if (joke == null) return NotFound();

            return View(joke);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Joke joke)
        {
            if (id != joke.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joke);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokeExists(joke.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(joke);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Jokes.FirstOrDefaultAsync(m => m.Id == id);
            if (joke == null) return NotFound();

            return View(joke);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);

            if (joke != null)
            {
                _context.Jokes.Remove(joke);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JokeExists(int id)
        {
            return _context.Jokes.Any(e => e.Id == id);
        }
    }
}