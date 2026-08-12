namespace SmokinPanSite.Models;

public record DishHighlight(string Name, string Description, string ImageUrl);

public record Testimonial(string Quote, string CustomerName, string? Role);

public class HomeViewModel
{
    public IReadOnlyList<DishHighlight> Dishes { get; init; } = [];
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = [];
}
