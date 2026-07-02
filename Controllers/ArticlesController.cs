using HalalStocks.Services.Interfaces;
using HalalStocks.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HalalStocks.Controllers;

public class ArticlesController : Controller
{
    private readonly IArticleService _articleService;
    private const int PageSize = 12;
    public ArticlesController(IArticleService articleService) => _articleService = articleService;

    public async Task<IActionResult> Index(int page = 1)
    {
        var (articles, total) = await _articleService.GetPublishedAsync(page, PageSize);
        return View(new ArticleListViewModel
        {
            Articles = articles,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(total / (double)PageSize)
        });
    }

    [Route("articles/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var article = await _articleService.GetByIdAsync(id);
        if (article == null || !article.IsPublished) return NotFound();
        return View(new ArticleDetailViewModel { Article = article });
    }
}
