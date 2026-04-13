using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services.Interfaces
{
    /// <summary>
    /// Interface for Article Service - Enables mocking and testing
    /// </summary>
    public interface IArticleService
    {
        /// <summary>
        /// Get all articles from backend
        /// </summary>
        Task<List<Article>?> GetAllAsync();

        /// <summary>
        /// Get article by ID from backend
        /// </summary>
        Task<Article?> GetByIdAsync(int id);

        /// <summary>
        /// Create new article in backend
        /// </summary>
        Task<Article?> CreateAsync(Article article);

        /// <summary>
        /// Update existing article in backend
        /// </summary>
        Task<Article?> UpdateAsync(Article article);

        /// <summary>
        /// Delete article by ID in backend
        /// </summary>
        Task DeleteAsync(int id);
    }
}
