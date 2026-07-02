using HalalStocks.Models;
using HalalStocks.Services.Interfaces;
using HalalStocks.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HalalStocks.Controllers;

public class HomeController : Controller
{
    private readonly IStockService _stockService;
    private readonly IArticleService _articleService;
    private const int PageSize = 20;

    public HomeController(IStockService stockService, IArticleService articleService)
    {
        _stockService = stockService;
        _articleService = articleService;
    }

    public async Task<IActionResult> Index(string? search, List<int>? categoryIds, List<int>? indexIds, ShariahStatus? shariahStatus, int page = 1)
    {
        var searchSubmitted = !string.IsNullOrWhiteSpace(search) || (categoryIds != null && categoryIds.Count > 0) || (indexIds != null && indexIds.Count > 0) || shariahStatus.HasValue || page > 1;

        IEnumerable<Stock> stocks = new List<Stock>();
        int total = 0;
        if (searchSubmitted)
        {
            (stocks, total) = await _stockService.GetStocksAsync(search, categoryIds, shariahStatus, indexIds, page, PageSize);
        }

        var categories = await _stockService.GetCategoriesAsync();
        var indices = await _stockService.GetIndicesAsync();
        var latestArticles = await _articleService.GetLatestAsync(3);

        var vm = new HomeViewModel
        {
            Stocks = stocks,
            Categories = categories,
            Indices = indices,
            LatestArticles = latestArticles,
            Search = search,
            CategoryIds = categoryIds ?? new List<int>(),
            IndexIds = indexIds ?? new List<int>(),
            ShariahStatus = shariahStatus,
            CurrentPage = page,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)PageSize),
            SearchSubmitted = searchSubmitted
        };
        return View(vm);
    }

    [Route("error/{code:int}")]
    public IActionResult Error(int code)
    {
        ViewBag.Code = code;
        return View("~/Views/Shared/Error.cshtml");
    }
}
