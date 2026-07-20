using Domain.Entities;

namespace Application.News;

public interface INewsRepository
{
    Task<List<NewsArticle>> GetPublishedAsync(int page = 1, int pageSize = 9);
    Task<List<NewsArticle>> GetAllAsync();
    Task<NewsArticle?> GetBySlugAsync(string slug);
    Task<NewsArticle?> GetByIdAsync(int id);
    Task<NewsArticle> CreateAsync(NewsArticle article);
    Task<NewsArticle> UpdateAsync(NewsArticle article);
    Task DeleteAsync(int id);
    Task<int> CountPublishedAsync();
}
