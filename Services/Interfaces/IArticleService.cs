using HalalStocks.Models;

namespace HalalStocks.Services.Interfaces;

public interface IArticleService
{
    Task<(IEnumerable<Article> Items, int TotalCount)> GetPublishedAsync(int page, int pageSize);
    Task<Article?> GetByIdAsync(int id);
    Task<IEnumerable<Article>> GetLatestAsync(int count);
    Task<(IEnumerable<Article> Items, int TotalCount)> GetAllAsync(int page, int pageSize);
    Task<Article> CreateAsync(Article article);
    Task<Article> UpdateAsync(Article article);
    Task DeleteAsync(int id);
    Task TogglePublishAsync(int id);
}
