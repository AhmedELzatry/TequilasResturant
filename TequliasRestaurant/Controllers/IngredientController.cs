using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TequliasRestaurant.Data;
using TequliasRestaurant.Models;

namespace TequliasRestaurant.Controllers
{
    [Authorize(Roles = "Admin,Owner")]
    public class IngredientController : Controller
    {

        private readonly ApplicationDbContext _context;

        public IngredientController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ingredients = from i in _context.Ingredients
                              select i;

            return View(await ingredients.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var ingredient = await _context.Ingredients
                .Include(pi => pi.ProductIngredients)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(x => x.IngredientId == id);

            if (ingredient == null)
            {
                return NotFound();
            }

            return View(ingredient);
        }

        //Ingredient/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IngredientId, Name")] Ingredient ingredient) 
        {
            if(ModelState.IsValid)
            {
                await _context.Ingredients.AddAsync(ingredient);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ingredient);
        }

        //Ingredient/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            return View(await _context.Ingredients.FindAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Ingredient ingredient)
        {
            var i = await _context.Ingredients.FindAsync(ingredient.IngredientId);
            _context.Ingredients.Remove(i);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _context.Ingredients.FindAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Ingredient ingredient)
        {
            if (ModelState.IsValid)
            {
                 _context.Ingredients.Update(ingredient);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ingredient);
        }
    }
}
