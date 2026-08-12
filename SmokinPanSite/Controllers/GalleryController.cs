using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Album ảnh: 8 nhóm ảnh không gian, 2 cơ sở x 4 khu vực.
// Last modified: 2026-08-12
public class GalleryController : Controller
{
    [HttpGet("/album-anh")]
    public IActionResult Index() => View();
}
