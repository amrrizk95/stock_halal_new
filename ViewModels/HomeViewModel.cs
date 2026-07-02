using HalalStocks.Models;

namespace HalalStocks.ViewModels;

public class HomeViewModel
{
    public IEnumerable<Stock> Stocks { get; set; } = new List<Stock>();
    public IEnumerable<StockCategory> Categories { get; set; } = new List<StockCategory>();
    public IEnumerable<Article> LatestArticles { get; set; } = new List<Article>();
    public IEnumerable<StockIndex> Indices { get; set; } = new List<StockIndex>();
    public string? Search { get; set; }
    public List<int> CategoryIds { get; set; } = new();
    public List<int> IndexIds { get; set; } = new();
    public ShariahStatus? ShariahStatus { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool SearchSubmitted { get; set; }
}
