using Application.News;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NewsRepository(AppDbContext db) : INewsRepository
{
    public Task<List<NewsArticle>> GetPublishedAsync(int page, int pageSize) =>
        db.NewsArticles
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public Task<List<NewsArticle>> GetAllAsync() =>
        db.NewsArticles.OrderByDescending(a => a.CreatedAt).ToListAsync();

    public Task<NewsArticle?> GetBySlugAsync(string slug) =>
        db.NewsArticles.FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);

    public Task<NewsArticle?> GetByIdAsync(int id) =>
        db.NewsArticles.FindAsync(id).AsTask();

    public async Task<NewsArticle> CreateAsync(NewsArticle article)
    {
        db.NewsArticles.Add(article);
        await db.SaveChangesAsync();
        return article;
    }

    public async Task<NewsArticle> UpdateAsync(NewsArticle article)
    {
        db.NewsArticles.Update(article);
        await db.SaveChangesAsync();
        return article;
    }

    public async Task DeleteAsync(int id)
    {
        var article = await db.NewsArticles.FindAsync(id);
        if (article is not null)
        {
            db.NewsArticles.Remove(article);
            await db.SaveChangesAsync();
        }
    }

    public Task<int> CountPublishedAsync() =>
        db.NewsArticles.CountAsync(a => a.IsPublished);
}
