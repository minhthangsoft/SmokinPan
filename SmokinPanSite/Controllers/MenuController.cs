using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Thực đơn: hiển thị 8 ảnh trang thực đơn thật (bản gốc dùng ảnh scan, không phải bảng giá dạng text).
// Last modified: 2026-08-13
public class MenuController : Controller
{
    [HttpGet("/thuc-don")]
    public IActionResult Index()
    {
        var pageSlugs = Enumerable.Range(1, 8).Select(i => i.ToString("D2"));
        return View(pageSlugs);
    }
}
