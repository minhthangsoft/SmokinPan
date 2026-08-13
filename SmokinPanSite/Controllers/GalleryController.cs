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
        // 4 ảnh không gian thật — khác Vị An có 8 nhóm/2 cơ sở, không bịa thêm ảnh.
        var groups = new[]
        {
            new GalleryImageGroup("Không gian quán - ngày khai trương", "/images/smokinpan/interior-grand-opening.jpg"),
            new GalleryImageGroup("Khu vực gọi món - bảng thực đơn điện tử", "/images/smokinpan/interior-menu-board.jpg"),
            new GalleryImageGroup("Không gian dùng bữa", "/images/smokinpan/interior-full-room.jpg"),
            new GalleryImageGroup("Góc trang trí món ăn trên tường quán", "/images/smokinpan/interior-wall-posters.jpg"),
        };

        var model = new GalleryViewModel { Groups = groups };
        return View(model);
    }
}
