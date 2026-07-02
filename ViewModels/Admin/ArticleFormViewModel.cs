namespace HalalStocks.ViewModels.Admin;

public class ArticleFormViewModel
{
    public int Id { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string ContentAr { get; set; } = string.Empty;
    public string? ExistingImagePath { get; set; }
    public IFormFile? FeaturedImage { get; set; }
    public bool IsPublished { get; set; }
}
