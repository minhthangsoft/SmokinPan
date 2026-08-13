using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang chủ: hero, tóm tắt giới thiệu, món ăn nổi bật, đánh giá khách hàng.
// Last modified: 2026-08-12
public class HomeController : Controller
{
    // Xem docs/BUSINESS_REQUIREMENTS.md#trang-chủ cho nội dung thật (Smokin'Pan, lấy từ Facebook chính chủ).
    // Last modified: 2026-08-13
    [HttpGet("/")]
    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            HeroSlides =
            [
                new HeroSlide("/images/smokinpan/hero-interior-01.jpg", "Không gian quán Smokin'Pan (1)"),
                new HeroSlide("/images/smokinpan/hero-interior-02.jpg", "Không gian quán Smokin'Pan (2)"),
                new HeroSlide("/images/smokinpan/hero-interior-03.jpg", "Không gian quán Smokin'Pan (3)"),
                new HeroSlide("/images/smokinpan/hero-interior-04.jpg", "Không gian quán Smokin'Pan (4)"),
                new HeroSlide("/images/smokinpan/hero-interior-05.jpg", "Không gian quán Smokin'Pan (5)"),
            ],
            AboutImages =
            [
                new CarouselImage("/images/smokinpan/interior-grand-opening.jpg", "Không gian quán Smokin'Pan 1"),
                new CarouselImage("/images/smokinpan/interior-menu-board.jpg", "Không gian quán Smokin'Pan 2"),
            ],
            Dishes =
            [
                new DishHighlight("Spaghetti sốt bò băm", "Mỳ Ý sốt bò băm đậm đà, phục vụ nóng hổi trên chảo gang.", "/images/smokinpan/dish-spaghetti.jpg"),
                new DishHighlight("Gà kim chi phô mai", "Gà xào kim chi phủ phô mai béo ngậy, ăn kèm cơm và bắp ngọt.", "/images/smokinpan/dish-ga-kim-chi-pho-mai.jpg"),
                new DishHighlight("Cơm burger sinh đôi sốt teriyaki", "Hai miếng burger phô mai sốt teriyaki, ăn kèm cơm, kim chi và canh rong biển.", "/images/smokinpan/dish-com-burger-sinh-doi.jpg"),
                new DishHighlight("Cơm bò thái lát & trứng", "Bò thái lát nóng hổi đậm đà, ăn kèm trứng, rau củ tươi và canh rong biển.", "/images/smokinpan/dish-com-bo-thai-lat-trung.jpg"),
            ],
            SpaceImages =
            [
                new CarouselImage("/images/smokinpan/interior-menu-board.jpg", "Khu vực gọi món - bảng thực đơn điện tử"),
                new CarouselImage("/images/smokinpan/interior-full-room.jpg", "Không gian dùng bữa Smokin'Pan"),
                new CarouselImage("/images/smokinpan/interior-wall-posters.jpg", "Góc trang trí món ăn trên tường quán"),
            ],
            // Chỉ có 1 đánh giá thật trên Facebook (đã xác nhận qua facebook.com/smokinpan/reviews, 2026-08-13) — hiển thị dạng thẻ đơn, carousel.js tự bỏ qua autoplay/dot khi chỉ có 1 slide.
            Testimonials =
            [
                new Testimonial("Ngon, giá cả hợp lý, ra món nhanh", "Canh Ta", null, null),
            ],
            // Video khách quay tại quán (người dùng cung cấp) — thay cho mục "Truyền thông" vì chưa có báo/kênh chính thức nào nhắc đến.
            ReviewVideoUrl = "/videos/review-customer.mp4",
            ReviewVideoPosterUrl = "/images/smokinpan/review-customer-poster.jpg",
        };

        return View(model);
    }

    // Trang hiển thị lỗi khi có exception 500 ở production (đích của UseExceptionHandler trong Program.cs).
    // Last modified: 2026-08-12
    [HttpGet("/Home/Error")]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
