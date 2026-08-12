using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Giới thiệu: triết lý thương hiệu, giải nghĩa tên "Vị An".
// Last modified: 2026-08-12
public class AboutController : Controller
{
    [HttpGet("/gioi-thieu")]
    public IActionResult Index() => View();
}
