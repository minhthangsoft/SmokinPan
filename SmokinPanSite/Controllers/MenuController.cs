using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Thực đơn: chỉ hiển thị 4 món có ảnh thật, không bịa giá/danh mục (quyết định 2026-08-13).
// Last modified: 2026-08-13
public class MenuController : Controller
{
    [HttpGet("/thuc-don")]
    public IActionResult Index()
    {
        var dishes = new[]
        {
            new DishHighlight("Spaghetti sốt bò băm", "Mỳ Ý sốt bò băm đậm đà, phục vụ nóng hổi trên chảo gang.", "/images/smokinpan/dish-spaghetti.jpg"),
            new DishHighlight("Gà kim chi phô mai", "Gà xào kim chi phủ phô mai béo ngậy, ăn kèm cơm và bắp ngọt.", "/images/smokinpan/dish-ga-kim-chi-pho-mai.jpg"),
            new DishHighlight("Cơm burger sinh đôi sốt teriyaki", "Hai miếng burger phô mai sốt teriyaki, ăn kèm cơm, kim chi và canh rong biển.", "/images/smokinpan/dish-com-burger-sinh-doi.jpg"),
            new DishHighlight("Cơm bò thái lát & trứng", "Bò thái lát nóng hổi đậm đà, ăn kèm trứng, rau củ tươi và canh rong biển.", "/images/smokinpan/dish-com-bo-thai-lat-trung.jpg"),
        };
        return View(dishes);
    }
}
