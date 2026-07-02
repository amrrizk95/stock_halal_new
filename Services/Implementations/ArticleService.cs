using HalalStocks.Data;
using HalalStocks.Models;
using HalalStocks.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HalalStocks.Services.Implementations;

public class ArticleService : IArticleService
{
    private readonly AppDbContext _db;
    public ArticleService(AppDbContext db) => _db = db;

    public async Task<(IEnumerable<Article> Items, int TotalCount)> GetPublishedAsync(int page, int pageSize)
    {
        var query = _db.Articles.Include(a => a.Author)
            .Where(a => a.IsPublished).OrderByDescending(a => a.PublishedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Article?> GetByIdAsync(int id) =>
        await _db.Articles.Include(a => a.Author).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<IEnumerable<Article>> GetLatestAsync(int count) =>
        await _db.Articles.Include(a => a.Author)
            .Where(a => a.IsPublished).OrderByDescending(a => a.PublishedAt)
            .Take(count).ToListAsync();

    public async Task<(IEnumerable<Article> Items, int TotalCount)> GetAllAsync(int page, int pageSize)
    {
        var query = _db.Articles.Include(a => a.Author).OrderByDescending(a => a.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        article.CreatedAt = DateTime.UtcNow;
        article.UpdatedAt = DateTime.UtcNow;
        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return article;
    }

    public async Task<Article> UpdateAsync(Article article)
    {
        article.UpdatedAt = DateTime.UtcNow;
        _db.Articles.Update(article);
        await _db.SaveChangesAsync();
        return article;
    }

    public async Task DeleteAsync(int id)
    {
        var article = await _db.Articles.FindAsync(id);
        if (article != null) { _db.Articles.Remove(article); await _db.SaveChangesAsync(); }
    }

    public async Task TogglePublishAsync(int id)
    {
        var article = await _db.Articles.FindAsync(id);
        if (article == null) return;
        article.IsPublished = !article.IsPublished;
        article.PublishedAt = article.IsPublished ? DateTime.UtcNow : null;
        article.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
