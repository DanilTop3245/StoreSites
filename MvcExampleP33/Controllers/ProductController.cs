using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcExampleP33.Models;
using MvcExampleP33.Models.Forms;
using MvcExampleP33.Services;

namespace MvcExampleP33.Controllers;

[Authorize(Roles=RoleConstants.Admin)]
[Authorize(Roles=RoleConstants.Manager)]
public class ProductController(StoreContext context, FileStorageService fileStorageService) : Controller
{
    // /Product/Index
    
    public async Task<IActionResult> Index() 
    {
        var list = await context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .ToListAsync();

        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Categories"] = await context.Categories.ToListAsync();
        return View(new ProductForm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductForm form)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Categories"] = await context.Categories.ToListAsync();
            return View(form);
        }

        var product = new Product
        {
            Title = form.Title,
            Description = form.Description,
            Price = form.Price,
            Category = await context.Categories.FirstAsync(c => c.Id == form.CategoryId)
        };

        if (form.Images != null)
        {
            foreach (var file in form.Images.Where(f => f.Length > 0))
            {
                var fileName = await fileStorageService.SaveFileAsync(file);
                product.Images.Add(new ImageFile { FileName = fileName });
            }
        }

        context.Add(product);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await context.Products
            .Include(p => p.Images)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        ViewData["Categories"] = await context.Categories.ToListAsync();
        ViewBag.Images = product.Images;

        return View(new ProductForm
        {
            Title = product.Title,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.Category.Id
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProductForm form)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Categories"] = await context.Categories.ToListAsync();
            return View(form);
        }

        var product = await context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        product.Title = form.Title;
        product.Description = form.Description;
        product.Price = form.Price;
        product.Category = await context.Categories.FirstAsync(c => c.Id == form.CategoryId);

        // добавляем новые изображения, старые НЕ трогаем
        if (form.Images != null)
        {
            foreach (var file in form.Images.Where(f => f.Length > 0))
            {
                var fileName = await fileStorageService.SaveFileAsync(file);
                product.Images.Add(new ImageFile { FileName = fileName });
            }
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        foreach (var img in product.Images)
        {
            fileStorageService.DeleteFile(img.FileName);
        }

        context.Remove(product);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
