using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;

namespace SmokinPanSite.Controllers;

// Danh sách yêu cầu đặt bàn cho admin xem, mới nhất trước.
// Last modified: 2026-08-12
[Authorize]
[Route("admin/bookings")]
public class AdminBookingsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminBookingsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var bookings = await _db.BookingRequests
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(bookings);
    }
}
