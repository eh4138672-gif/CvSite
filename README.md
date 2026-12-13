# CvSite - GitHub Portfolio API

## Project Overview

A RESTful Web API developed using C# and .NET 10.
The application integrates with GitHub to retrieve
repository information, display a developer's portfolio,
and search public repositories.

## Features

- GitHub integration using Octokit.
- Retrieve repository information:
  - Repository name and description.
  - Programming languages.
  - Last commit date.
  - Stars and pull requests.
  - Repository links.
- Search repositories by name, language and username.
- Input validation and HTTP error responses.
- In-memory caching using the Decorator design pattern.
- Dependency Injection.
- Swagger UI for API testing.
- Secure token configuration using User Secrets.

## Technologies

- C#
- .NET 10
- ASP.NET Core Web API
- Octokit
- Scrutor
- Swagger
- IMemoryCache
- Git and GitHub

## Project Structure

CvSite/
- CvSite.Api/
  - Controllers/
  - CachedGitHubService.cs
  - Program.cs
- CvSite.Service/
  - Models/
  - GitHubService.cs
  - IGitHubService.cs
  - GitHubIntegrationOptions.cs

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/github/portfolio | Retrieve portfolio |
| GET | /api/github/search | Search repositories |

### Search Example

GET /api/github/search?language=CSharp

At least one search parameter is required.
Otherwise, the API returns HTTP 400.

## Installation and Setup

Clone the repository:

```bash
git clone https://github.com/eh4138672-gif/CvSite.git
cd CvSite
dotnet restore
cd CvSite.Api
```

Configure GitHub credentials:

```bash
dotnet user-secrets init
dotnet user-secrets set "GitHubIntegrationOptions:UserName" "YOUR_USERNAME"
dotnet user-secrets set "GitHubIntegrationOptions:Token" "YOUR_TOKEN"
```

Run the application:

```bash
dotnet run
```

Open Swagger:

http://localhost:5286/swagger

## Caching

The application uses IMemoryCache and the Decorator
design pattern to reduce unnecessary GitHub API requests
and improve response times.

## Bonus Challenge - Smart Cache Invalidation

The application implements an activity-based cache
invalidation mechanism using the GitHub Events API.

- Retrieves the latest GitHub user activity.
- Compares the activity timestamp with the cached data timestamp.
- Refreshes the portfolio when new activity is detected.
- Returns cached data when no new activity is detected.

This mechanism reduces unnecessary API requests
and improves application performance.

## Security

GitHub credentials are stored using User Secrets
and must never be committed to the repository.

The API is intended for local development and testing.
Authentication should be added before public deployment,
especially when accessing private repository information.
