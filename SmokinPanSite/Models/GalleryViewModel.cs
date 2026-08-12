namespace SmokinPanSite.Models;

public record GalleryImageGroup(string Title, string ImageSlug);

public class GalleryViewModel
{
    public IReadOnlyList<GalleryImageGroup> Groups { get; init; } = [];
}
