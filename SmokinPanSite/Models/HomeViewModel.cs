namespace SmokinPanSite.Models;

public record HeroSlide(string ImageUrl, string Alt);

public record CarouselImage(string ImageUrl, string Alt);

public record DishHighlight(string Name, string Description, string ImageUrl);

public record Testimonial(string Quote, string CustomerName, string? Role, string? AvatarUrl);

public class HomeViewModel
{
    public IReadOnlyList<HeroSlide> HeroSlides { get; init; } = [];
    public IReadOnlyList<CarouselImage> AboutImages { get; init; } = [];
    public IReadOnlyList<DishHighlight> Dishes { get; init; } = [];
    public IReadOnlyList<CarouselImage> SpaceImages { get; init; } = [];
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = [];
    public string? ReviewVideoUrl { get; init; }
    public string? ReviewVideoPosterUrl { get; init; }
}
