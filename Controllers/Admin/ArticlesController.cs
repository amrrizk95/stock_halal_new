using HalalStocks.Models;
using HalalStocks.Services.Interfaces;
using HalalStocks.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HalalStocks.Controllers.Admin;

[Authorize(Roles = "SuperAdmin,Admin,Editor")]
[Route("admin/articles")]
public class ArticlesController : Controller
{
    private readonly IArticleService _articleService;
    private readonly IStorageService _storage;

    public ArticlesController(IArticleService articleService, IStorageService storage)
    {
        _articleService = articleService;
        _storage        = storage;
    }

    [Route("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var (articles, total) = await _articleService.GetAllAsync(page, 20);
        ViewBag.TotalPages = (int)Math.Ceiling(total / 20.0);
        ViewBag.CurrentPage = page;
        return View("~/Views/Admin/Articles/Index.cshtml", articles);
    }

    [Route("create")]
    public IActionResult Create() =>
        View("~/Views/Admin/Articles/Create.cshtml", new ArticleFormViewModel());

    [HttpPost, Route("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ArticleFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Admin/Articles/Create.cshtml", vm);

        var article = new Article
        {
            TitleAr = vm.TitleAr,
            ContentAr = vm.ContentAr,
            IsPublished = vm.IsPublished,
            PublishedAt = vm.IsPublished ? DateTime.UtcNow : null,
            AuthorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            FeaturedImagePath = await _storage.UploadAsync(vm.FeaturedImage!, "articles")
        };
        await _articleService.CreateAsync(article);
        TempData["Success"] = "تم إضافة المقال بنجاح";
        return Redirect("/admin/articles");
    }

    [Route("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var article = await _articleService.GetByIdAsync(id);
        if (article == null) return NotFound();
        return View("~/Views/Admin/Articles/Edit.cshtml", new ArticleFormViewModel
        {
            Id = article.Id,
            TitleAr = article.TitleAr,
            ContentAr = article.ContentAr,
            ExistingImagePath = article.FeaturedImagePath,
            IsPublished = article.IsPublished
        });
    }

    [HttpPost, Route("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ArticleFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Admin/Articles/Edit.cshtml", vm);

        var article = await _articleService.GetByIdAsync(id);
        if (article == null) return NotFound();
        article.TitleAr = vm.TitleAr;
        article.ContentAr = vm.ContentAr;
        article.IsPublished = vm.IsPublished;
        if (vm.IsPublished && !article.PublishedAt.HasValue)
            article.PublishedAt = DateTime.UtcNow;
        else if (!vm.IsPublished)
            article.PublishedAt = null;
        if (vm.FeaturedImage != null)
            article.FeaturedImagePath = await _storage.UploadAsync(vm.FeaturedImage, "articles");
        await _articleService.UpdateAsync(article);
        TempData["Success"] = "تم تحديث المقال بنجاح";
        return Redirect("/admin/articles");
    }

    [HttpPost, Route("delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _articleService.DeleteAsync(id);
        TempData["Success"] = "تم حذف المقال";
        return Redirect("/admin/articles");
    }

    [HttpPost, Route("toggle-publish/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublish(int id)
    {
        await _articleService.TogglePublishAsync(id);
        return Redirect("/admin/articles");
    }

}
