using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;

namespace SmokinPanSite.Controllers;

// Danh sách tin nhắn liên hệ cho admin xem, mới nhất trước.
// Last modified: 2026-08-12
[Authorize]
[Route("admin/contacts")]
public class AdminContactsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminContactsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var messages = await _db.ContactMessages
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return View(messages);
    }
}
