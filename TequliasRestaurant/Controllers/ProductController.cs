using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TequliasRestaurant.Data;
using TequliasRestaurant.Models;

namespace TequliasRestaurant.Controllers
{
    [Authorize(Roles = "Admin,Owner")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Product
        public async Task<IActionResult> Index(string searchString)
        {
            if (!string.IsNullOrEmpty(searchString))
            {
                var applicationDbContextByName = _context.Products.Include(p => p.Category).Where(p => p.Name.ToLower().Contains(searchString.ToLower()));
                return View(await applicationDbContextByName.ToListAsync());
            }
            return View(await _context.Products.Include(p => p.Category).ToListAsync());
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> AddEdit(int id)
        {
            ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
            ViewBag.Categories = await _context.Categories.ToListAsync();
            if (id == 0)
            {
                ViewBag.Operation = "Add";
                return View(new Product());
            }
            else
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .Include(pi => pi.ProductIngredients)
                    .ThenInclude(i => i.Ingredient)
                    .FirstOrDefaultAsync(x => x.ProductId == id);
                if (product == null)
                {
                    return NotFound();
                }
                ViewBag.Operation = "Edit";
                return View(product);
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddEdit(Product product, int[] ingredientIds, int catId)
        {
            ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
            ViewBag.Categories = await _context.Categories.ToListAsync();
            if (ModelState.IsValid)
            {

                if (product.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + product.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(fileStream);
                    }
                    product.ImageUrl = uniqueFileName;
                }
                if (product.ProductId == 0)
                {
                      
                    product.CategoryId = catId;

                    foreach (int id in ingredientIds)
                    {
                        product.ProductIngredients?.Add(new ProductIngredient { ProductId = product.ProductId, IngredientId = id });
                    }

                    await _context.Products.AddAsync(product);
                    await _context.SaveChangesAsync();

                    //return RedirectToAction("Index", "Product");
                }
                else
                {
                    var dbProduct = await _context.Products
                        .Include(p => p.Category)
                    .Include(pi => pi.ProductIngredients)
                    .ThenInclude(i => i.Ingredient)
                    .SingleOrDefaultAsync(p => p.ProductId == product.ProductId);

                    if (dbProduct == null)
                    {
                        ModelState.AddModelError("", "Product not found.");
                        ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        return View(product);
                    }


                    dbProduct.Name = product.Name;
                    dbProduct.Description = product.Description;
                    dbProduct.Price = product.Price;
                    dbProduct.Stock = product.Stock;
                    dbProduct.CategoryId = catId;

                    dbProduct.ProductIngredients?.Clear();

                    foreach (int ingredientId in ingredientIds)
                    {
                        dbProduct.ProductIngredients?.Add(new ProductIngredient { IngredientId = ingredientId, ProductId = product.ProductId });
                    }

                   
                    try
                    {
                        _context.Products.Update(dbProduct);
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Error: {ex.GetBaseException().Message}");
                        ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        return View(product);
                    }

                    //return RedirectToAction("Index", "Product");
                }
                
            }
            return RedirectToAction("Index", "Product");
        }



        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Product not found.");
                return RedirectToAction("Index");
            }
        }
    }
}
