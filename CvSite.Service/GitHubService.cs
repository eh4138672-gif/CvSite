using CvSite.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace CvSite.Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly string _userName;

    public GitHubService(IOptions<GitHubIntegrationOptions> options)
    {
        _userName = options.Value.UserName;
        _client = new GitHubClient(new ProductHeaderValue("CvSite"));
        _client.Credentials = new Credentials(options.Value.Token);
    }

    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        var repos = await _client.Repository.GetAllForCurrent();
        var tasks = repos.Select(repo => BuildRepositoryInfoAsync(repo));
        var result = await Task.WhenAll(tasks);
        return result.ToList();
    }

    private async Task<RepositoryInfo> BuildRepositoryInfoAsync(Repository repo)
    {
        var owner = repo.Owner.Login;
        var name = repo.Name;

        var languages = await _client.Repository.GetAllLanguages(owner, name);

        DateTimeOffset? lastCommit = null;
        try
        {
            var commits = await _client.Repository.Commit.GetAll(owner, name,
                new ApiOptions { PageSize = 1, PageCount = 1 });
            lastCommit = commits.FirstOrDefault()?.Commit.Author.Date;
        }
        catch (ApiException)
        {
        }

        var pullRequests = await _client.PullRequest.GetAllForRepository(owner, name,
            new PullRequestRequest { State = ItemStateFilter.All });

        return new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = languages.Select(l => l.Name).ToList(),
            LastCommitDate = lastCommit,
            Stars = repo.StargazersCount,
            PullRequestsCount = pullRequests.Count,
            HtmlUrl = repo.HtmlUrl,
            Homepage = repo.Homepage
        };
    }

    public async Task<List<RepositoryInfo>> SearchRepositoriesAsync(
        string? repoName, string? language, string? userName)
    {
        var request = string.IsNullOrWhiteSpace(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName)
            {
                In = new[] { InQualifier.Name }
            };

        if (!string.IsNullOrWhiteSpace(language) &&
            Enum.TryParse<Language>(language, ignoreCase: true, out var lang))
        {
            request.Language = lang;
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            request.User = userName;
        }

        var result = await _client.Search.SearchRepo(request);

        return result.Items.Select(repo => new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = repo.Language is null
                ? new List<string>()
                : new List<string> { repo.Language },
            Stars = repo.StargazersCount,
            HtmlUrl = repo.HtmlUrl,
            Homepage = repo.Homepage
        }).ToList();
    }

    public async Task<DateTimeOffset?> GetLastUserActivityAsync()
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(_userName,
            new ApiOptions { PageSize = 1, PageCount = 1 });

        return events.FirstOrDefault()?.CreatedAt;
    }
}