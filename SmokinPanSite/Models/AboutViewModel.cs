namespace SmokinPanSite.Models;

public record GalleryPhoto(string ImageUrl, string Alt);

public class AboutViewModel
{
    public IReadOnlyList<GalleryPhoto> GalleryPhotos { get; init; } = [];
}
