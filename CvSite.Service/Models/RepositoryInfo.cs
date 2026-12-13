namespace CvSite.Service.Models;

public class RepositoryInfo
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public List<string> Languages { get; set; } = new();
    public DateTimeOffset? LastCommitDate { get; set; }
    public int Stars { get; set; }
    public int PullRequestsCount { get; set; }
    public string HtmlUrl { get; set; } = "";
    public string? Homepage { get; set; }
}