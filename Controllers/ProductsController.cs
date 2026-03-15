using KidsStore.Data;
using KidsStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace KidsStore.Controllers
{
    // this controller manage the product pages
    // im learning how asp.net mvc works here
    // doc: https://learn.microsoft.com/aspnet/core/mvc/controllers/actions
    public class ProductsController : Controller
    {
        // DbContext to connect with database
        // asp.net inject this automatic using dependency injection
        // still learning how this works
        // doc: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // LIST PRODUCTS
        // =========================

        // get all products from database
        // then send to view
        public IActionResult Index()
        {
            // ToList execute the query in database
            // using entity framework
            // doc: https://learn.microsoft.com/ef/core/querying/
            var products = _context.Products.ToList();

            return View(products);
        }

        // =========================
        // PRODUCT DETAILS
        // =========================

        public IActionResult Details(int id)
        {
            // search the product by id
            // FirstOrDefault return first result or null if not found
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound(); // return 404 page

            return View(product);
        }

        // =========================
        // OPEN CREATE PAGE
        // =========================

        // just open the form page
        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // SAVE PRODUCT
        // =========================

        // HttpPost because form send data using POST
        // doc: https://learn.microsoft.com/aspnet/core/mvc/models/model-binding
        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            // checking if model validation is ok
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            // uploading image file
            // IFormFile represent file from html form
            // doc: https://learn.microsoft.com/aspnet/core/mvc/models/file-uploads
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);

                // saving image inside wwwroot/images
                // wwwroot is public folder of the website
                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // saving the image path in database
                product.ImageUrl = "/images/" + fileName;
            }

            // add product in database
            _context.Products.Add(product);

            // save changes
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // =========================
        // OPEN EDIT PAGE
        // =========================

        public IActionResult Edit(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // =========================
        // SAVE EDIT
        // =========================

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile imageFile)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            // find the product in database
            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            // update fields
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;

            // update image if user upload new one
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);

                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                existingProduct.ImageUrl = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // =========================
        // CONFIRM DELETE PAGE
        // =========================

        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // =========================
        // EXECUTE DELETE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Delete(Product product)
        {
            var existingProduct = _context.Products.FirstOrDefault(p => p.Id == product.Id);

            if (existingProduct != null)
            {
                // removing product from database
                _context.Products.Remove(existingProduct);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}