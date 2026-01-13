using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ProductsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: Products
    public IActionResult Index(int? categoryId)
    {
        var products = _context.Products.Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
            products = products.Where(p => p.CategoryId == categoryId);

        return View(products.ToList());
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        PopulateCategoriesDropDown();
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product, IFormFile Image)
    {
        if (Image != null)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(Image.FileName);
            var path = Path.Combine(_env.WebRootPath, "uploads", fileName);
            using var stream = new FileStream(path, FileMode.Create);
            Image.CopyTo(stream);
            product.ImagePath = fileName;
        }

        if (!ModelState.IsValid)
        {
            PopulateCategoriesDropDown(product.CategoryId); // ✅ REQUIRED
            return View(product);
        }

        _context.Products.Add(product);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }


    // GET: Products/Edit
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null) return NotFound();

        PopulateCategoriesDropDown(product.CategoryId);
        return View(product);
    }

    // POST: Products/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Product product, IFormFile Image)
    {
        var existingProduct = _context.Products.AsNoTracking().FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct == null) return NotFound();

        var uploadPath = Path.Combine(_env.WebRootPath, "uploads");

        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        if (Image != null)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(Image.FileName);
            var path = Path.Combine(_env.WebRootPath, "uploads", fileName);
            using var stream = new FileStream(path, FileMode.Create);
            Image.CopyTo(stream);
            product.ImagePath = fileName;
        }
        else
        {
            product.ImagePath = existingProduct.ImagePath;
        }

        if (ModelState.IsValid)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        PopulateCategoriesDropDown(product.CategoryId);
        return View(product);
    }

    
    // GET: Products/Delete/5
    public IActionResult Delete(int id)
    {
        var product = _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);

        if (product == null) return NotFound();

        return View(product);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null) return NotFound();

        // Delete the image file if exists
        if (!string.IsNullOrEmpty(product.ImagePath))
        {
            var imagePath = Path.Combine(_env.WebRootPath, "uploads", product.ImagePath);
            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);
        }

        _context.Products.Remove(product);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }


    // Helper method to populate categories dropdown
    private void PopulateCategoriesDropDown(object selectedCategory = null)
    {
        var categories = _context.Categories.ToList();

        ViewBag.Categories = new SelectList(
            categories,
            "Id",
            "Name",
            selectedCategory);
    }

}
