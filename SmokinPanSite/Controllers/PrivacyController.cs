using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Bảo mật thông tin: nội dung tĩnh, chỉ link từ Footer.
// Last modified: 2026-08-12
public class PrivacyController : Controller
{
    [HttpGet("/bao-mat-thong-tin")]
    public IActionResult Index() => View();
}
