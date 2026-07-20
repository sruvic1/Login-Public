using Domain.Entities;

namespace Application.News;

public class NewsService(INewsRepository repo)
{
    public Task<List<NewsArticle>> GetPublishedAsync(int page = 1, int pageSize = 9) =>
        repo.GetPublishedAsync(page, pageSize);

    public Task<List<NewsArticle>> GetAllAsync() => repo.GetAllAsync();

    public Task<NewsArticle?> GetBySlugAsync(string slug) => repo.GetBySlugAsync(slug);

    public Task<NewsArticle?> GetByIdAsync(int id) => repo.GetByIdAsync(id);

    public Task<int> CountPublishedAsync() => repo.CountPublishedAsync();

    public async Task<NewsArticle> SaveAsync(NewsArticle article)
    {
        article.Slug = GenerateSlug(article.Title);
        article.UpdatedAt = DateTime.UtcNow;

        return article.Id == 0
            ? await repo.CreateAsync(article)
            : await repo.UpdateAsync(article);
    }

    public Task DeleteAsync(int id) => repo.DeleteAsync(id);

    static string GenerateSlug(string title) =>
        System.Text.RegularExpressions.Regex
            .Replace(title.ToLowerInvariant().Trim(), @"[^a-z0-9\s-]", "")
            .Replace(' ', '-')
            .Trim('-');
}
