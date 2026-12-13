using CvSite.Service.Models;
namespace CvSite.Service;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolioAsync();
    Task<List<RepositoryInfo>> SearchRepositoriesAsync(string? repoName, string? language, string? userName);
    Task<DateTimeOffset?> GetLastUserActivityAsync();
}