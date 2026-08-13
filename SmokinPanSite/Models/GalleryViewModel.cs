namespace SmokinPanSite.Models;

public record GalleryImageGroup(string Title, string ImageUrl);

public class GalleryViewModel
{
    public IReadOnlyList<GalleryImageGroup> Groups { get; init; } = [];
}
