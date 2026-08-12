using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Thực đơn: stub — bản gốc chưa liệt kê món ăn nào (xem BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class MenuController : Controller
{
    [HttpGet("/thuc-don")]
    public IActionResult Index() => View();
}
