using Microsoft.AspNetCore.Mvc;
using Inventory.API.Data;
using Inventory.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase {
    private readonly ApplicationDbContext _db;
    public ProductsController(ApplicationDbContext db){ _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Products.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Product p){
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = p.Id }, p);
    }
}
