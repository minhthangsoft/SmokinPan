using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Giới thiệu: triết lý thương hiệu Smokin'Pan (lấy từ Facebook chính chủ), gallery ảnh không gian.
// Last modified: 2026-08-13
public class AboutController : Controller
{
    [HttpGet("/gioi-thieu")]
    public IActionResult Index()
    {
        var model = new AboutViewModel
        {
            // Chỉ có 2 ảnh không gian thật (quán mới khai trương, 1 cơ sở) — khác Vị An có 7 ảnh, không bịa thêm ảnh.
            GalleryPhotos =
            [
                new GalleryPhoto("/images/smokinpan/interior-grand-opening.jpg", "Không gian quán Smokin'Pan - ngày khai trương"),
                new GalleryPhoto("/images/smokinpan/interior-menu-board.jpg", "Không gian quán Smokin'Pan - khu vực dùng bữa"),
            ]
        };
        return View(model);
    }
}
