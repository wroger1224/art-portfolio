namespace ArtPortfolio.Controllers;

using ArtPortfolio.Data;
using ArtPortfolio.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class GalleryController : Controller
{
    private readonly AppDbContext _db;

    public GalleryController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        //a lambda expression to order artworks by creation date in descending order
        var artworks = await _db.Artworks.OrderByDescending(a => a.CreatedAt).ToListAsync();
        return View(artworks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var artwork = await _db.Artworks.FindAsync(id);
        if (artwork == null)
        {
            return NotFound();
        }
        return View(artwork);
    }
}
