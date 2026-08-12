using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Data;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Đặt bàn: hiển thị form (GET) và lưu yêu cầu vào DB (POST), không gửi email.
// Last modified: 2026-08-12
[Route("dat-ban")]
public class BookingController : Controller
{
    private readonly ApplicationDbContext _db;

    public BookingController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Hiển thị form đặt bàn trống, hoặc thông báo thành công sau khi submit (TempData).
    // Last modified: 2026-08-12
    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new BookingFormViewModel { AdultCount = 1 });
    }

    // Validate và lưu yêu cầu đặt bàn; Post/Redirect/Get để tránh submit lại khi F5.
    // Last modified: 2026-08-12
    [HttpPost("dat")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(BookingFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        _db.BookingRequests.Add(new BookingRequest
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Branch = model.Branch,
            ReservationDate = model.ReservationDate,
            ReservationTime = model.ReservationTime,
            AdultCount = model.AdultCount,
            ChildCount = model.ChildCount,
            Note = model.Note,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["BookingSuccess"] = true;
        return RedirectToAction(nameof(Index));
    }
}
