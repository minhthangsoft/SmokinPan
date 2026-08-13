using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang chủ: hero, tóm tắt giới thiệu, món ăn nổi bật, đánh giá khách hàng.
// Last modified: 2026-08-12
public class HomeController : Controller
{
    // Xem docs/BUSINESS_REQUIREMENTS.md#trang-chủ cho nội dung gốc.
    // Last modified: 2026-08-13
    [HttpGet("/")]
    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            HeroSlides =
            [
                new HeroSlide("/images/home/hero-1.jpg", "Vị An đạt Michelin Selected"),
                new HeroSlide("/images/home/hero-2.jpg", "Vị An đạt Michelin Selected"),
                new HeroSlide("/images/home/hero-3.jpg", "Đậm đà hương vị cơm Việt"),
            ],
            AboutImages =
            [
                new CarouselImage("/images/about/banner.jpg", "Về chúng tôi 1"),
                new CarouselImage("/images/about/photo-han00061.jpg", "Về chúng tôi 2"),
                new CarouselImage("/images/about/photo-han00028.jpg", "Về chúng tôi 3"),
                new CarouselImage("/images/about/photo-han00052.jpg", "Về chúng tôi 4"),
                new CarouselImage("/images/about/photo-drone.jpg", "Về chúng tôi 5"),
            ],
            // Site gốc gắn nhầm alt "Gỏi cuốn tôm" cho 3 ảnh này (lỗi nội dung cũ, xem docs/research/BEHAVIORS.md) — dùng alt đúng thay vì lặp lại lỗi.
            SpaceImages =
            [
                new CarouselImage("/images/home/khong-gian-1.jpg", "Không gian nhà hàng 1"),
                new CarouselImage("/images/home/khong-gian-2.jpg", "Không gian nhà hàng 2"),
                new CarouselImage("/images/home/khong-gian-3.jpg", "Không gian nhà hàng 3"),
            ],
            Dishes =
            [
                new DishHighlight("Gà nướng thảo mộc", "Gà được ướp thảo mộc vừa đủ, nướng chậm trên lửa để da vàng giòn, thịt mềm ngọt bên trong, hương lá thơm lan tỏa—mộc mạc mà tinh tế.", "/images/dishes/ga-nuong-thao-moc.jpg"),
                new DishHighlight("Cá quả nướng riềng mẻ", "Cá lăng được ướp giềng giã và mẻ chua dịu, nướng trên lửa vừa để dậy mùi thơm nồng, thịt cá săn chắc, béo ngọt, quyện vị chua thanh đặc trưng.", "/images/dishes/ca-qua-nuong-rieng-me.jpg"),
                new DishHighlight("Nem rán", "Nem được cuốn khéo tay, rán ngập dầu đến khi vỏ ngoài vàng ruộm, giòn tan, bên trong nhân mềm ngọt, dậy mùi thịt và gia vị quen thuộc.", "/images/dishes/nem-ran.jpg"),
                new DishHighlight("Gỏi cuốn tôm", "Tôm luộc tươi ngọt cuốn cùng bún, rau xanh và đặc biệt là phải có hành trần, một món ngon cổ truyền đậm đà bản sắc dân tộc.", "/images/dishes/goi-cuon-tom.jpg"),
            ],
            Testimonials =
            [
                new Testimonial("Nhà hàng cơm Vị An là nơi anh có thể tự tin rủ anh em bạn bè đi ăn những bữa cơm thân mật như tại nhà với những món ăn bình dân. Và sẽ là nơi anh ghé thường xuyên vào những ngày hè oi ả vì bia Sài Gòn rất mát", "A Quyết", "Doanh nhân", "/images/home/testimonials/1.webp"),
                new Testimonial("Một nơi để tìm về đúng nghĩa với mâm cơm Việt, những món ngon của bà của mẹ. Chúng mình gọi những món quen thuộc nhất nhưng đều ngon cả. Cùng bát canh cua rau mồng tơi siêu nhiều gạch cua kèm cà pháo muối giòn. Ăn xong sẽ có cả tráng miệng MIỄN PHÍ tặng kèm nữa. Quán cơm Vị An làm mình rất hài lòng", "Anh Công Vũ", "Food Blogger", "/images/home/testimonials/2.jpeg"),
                new Testimonial("Không gian đẹp, ấm cúng, đồ ăn ngon, phục vụ dễ thương, rất yêu thích quán cơm gia đình này", "Chị Quế", "Bác sỹ", "/images/home/testimonials/3.jpeg"),
                new Testimonial("Một bữa ăn thoả mãn cả về vị giác và thị giác. Không gian nhà hàng cơm Vị An phải nói là quá đẹp, góc nào cũng có hình xinh. Đồ ăn thì khỏi bàn, đúng vị gia đình nhưng lại được hình thức như nhà hàng 5 sao", "Chị Phương Anh", null, "/images/home/testimonials/4.jpeg"),
                new Testimonial("Rất ngon, lên đồ nhanh, phục vụ 10 điểm, nhà hàng cơm ngon Vị An", "Chị Thắm", null, "/images/home/testimonials/5.jpeg"),
                new Testimonial("Quán cơm mà không gian view hồ cứ phải gọi là xịn. Đồ ăn ngon, nên trải nghiệm set trong menu nha", "Chị Trang", "Marketer", "/images/home/testimonials/6.jpg"),
                new Testimonial("Không gian bài trí đẹp, thoáng. Đồ ăn nấu rất vừa ăn sạch sẽ nhân viên nhiệt tình", "Anh Phùng", "Kinh doanh", "/images/home/testimonials/7.jpeg"),
                new Testimonial("Lần đầu ra HN được bạn mời đi ăn quán này khá ưng. Không gian quán sạch, mát, đẹp. Phục vụ thì rất ưng bụng", "Chị Xuân", null, "/images/home/testimonials/8.jpeg"),
            ]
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
