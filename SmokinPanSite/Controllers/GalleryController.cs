using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Album ảnh: ảnh không gian quán Smokin'Pan (1 cơ sở, mới khai trương).
// Last modified: 2026-08-13
public class GalleryController : Controller
{
    [HttpGet("/album-anh")]
    public IActionResult Index()
    {
        // Chỉ có 2 ảnh không gian thật — khác Vị An có 8 nhóm/2 cơ sở, không bịa thêm ảnh.
        var groups = new[]
        {
            new GalleryImageGroup("Không gian quán - ngày khai trương", "/images/smokinpan/interior-grand-opening.jpg"),
            new GalleryImageGroup("Khu vực dùng bữa", "/images/smokinpan/interior-menu-board.jpg"),
        };

        var model = new GalleryViewModel { Groups = groups };
        return View(model);
    }
}
