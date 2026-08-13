using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Giới thiệu: triết lý thương hiệu, giải nghĩa tên "Vị An", gallery ảnh không gian.
// Last modified: 2026-08-13
public class AboutController : Controller
{
    [HttpGet("/gioi-thieu")]
    public IActionResult Index()
    {
        var model = new AboutViewModel
        {
            // Thứ tự khớp layout masonry bất đối xứng: [0]=ảnh lớn bên trái, [1..3]=cột giữa, [4..6]=cột phải.
            GalleryPhotos =
            [
                new GalleryPhoto("/images/about/gallery-1.jpg", "Không gian nhà hàng Vị An 1"),
                new GalleryPhoto("/images/about/gallery-2.jpg", "Không gian nhà hàng Vị An 2"),
                new GalleryPhoto("/images/about/photo-drone.jpg", "Không gian nhà hàng Vị An 3"),
                new GalleryPhoto("/images/about/gallery-4.jpg", "Không gian nhà hàng Vị An 4"),
                new GalleryPhoto("/images/about/gallery-5.jpg", "Không gian nhà hàng Vị An 5"),
                new GalleryPhoto("/images/about/photo-han00052.jpg", "Không gian nhà hàng Vị An 6"),
                new GalleryPhoto("/images/about/gallery-7.jpg", "Không gian nhà hàng Vị An 7"),
            ]
        };
        return View(model);
    }
}
