using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Data;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Liên hệ: hiển thị thông tin nhà hàng + form (GET), lưu tin nhắn vào DB (POST), không gửi email.
// Last modified: 2026-08-12
[Route("lien-he")]
public class ContactController : Controller
{
    private readonly ApplicationDbContext _db;

    public ContactController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Hiển thị form liên hệ trống, hoặc thông báo thành công sau khi submit (TempData).
    // Last modified: 2026-08-12
    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new ContactFormViewModel());
    }

    // Validate và lưu tin nhắn liên hệ; Post/Redirect/Get để tránh submit lại khi F5.
    // Last modified: 2026-08-12
    [HttpPost("gui")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        _db.ContactMessages.Add(new ContactMessage
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Message = model.Message,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["ContactSuccess"] = true;
        return RedirectToAction(nameof(Index));
    }
}
