using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Album ảnh: 8 nhóm ảnh không gian, 2 cơ sở x 4 khu vực.
// Last modified: 2026-08-12
public class GalleryController : Controller
{
    [HttpGet("/album-anh")]
    public IActionResult Index()
    {
        var groups = new[]
        {
            new GalleryImageGroup("Album ảnh không gian quán - 37 Quang Trung", "37-quang-trung/tong-quan"),
            new GalleryImageGroup("Không gian tầng 1 - 37 Quang Trung", "37-quang-trung/tang-1"),
            new GalleryImageGroup("Không gian tầng 2 - 37 Quang Trung", "37-quang-trung/tang-2"),
            new GalleryImageGroup("Phòng VIP - 37 Quang Trung", "37-quang-trung/phong-vip"),
            new GalleryImageGroup("Album ảnh không gian quán - 145 Hoàng Cầu", "145-hoang-cau/tong-quan"),
            new GalleryImageGroup("Không gian tầng 1 - 145 Hoàng Cầu", "145-hoang-cau/tang-1"),
            new GalleryImageGroup("Không gian tầng 2 - 145 Hoàng Cầu", "145-hoang-cau/tang-2"),
            new GalleryImageGroup("Phòng VIP - 145 Hoàng Cầu", "145-hoang-cau/phong-vip"),
        };

        var model = new GalleryViewModel { Groups = groups };
        return View(model);
    }
}
