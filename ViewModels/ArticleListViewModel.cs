using HalalStocks.Models;

namespace HalalStocks.ViewModels;

public class ArticleListViewModel
{
    public IEnumerable<Article> Articles { get; set; } = new List<Article>();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
}
