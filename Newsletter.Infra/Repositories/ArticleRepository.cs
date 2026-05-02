using System.Reflection;
using Newsletter.Core.Models;
using Newsletter.Core.Repositories.Abstractions;

namespace Newsletter.Infra.Repositories;

public class ArticleRepository : IArticleRepository
{
    public async Task<IEnumerable<Article>> GetFromLastWeekAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(150, cancellationToken);

        return
        [
            new Article(
                Title: "Dapper: Mapeando consultas complexas",
                Url: "https://blog.balta.io/dapper-mapeando-consultas-complexas/",
                Content: "Learn how to map complex queries using Dapper",
                DateTime.Now.AddDays(-1)
            ),
            new Article(
                Title: "FluentValidation: Validando seus domínios",
                Url: "https://blog.balta.io/fluent-validation/",
                Content: "A deep dive into domain validation with FluentValidation",
                DateTime.Now.AddDays(-2)
            ),
            new Article(
                Title: "Entity Framework: Performance com AsNoTracking",
                Url: "https://blog.balta.io/ef-performance",
                Content: "Boost your EF Core performance using the AsNoTracking",
                DateTime.Now.AddDays(-3)
            ),
            new Article(
                Title: "Minimal APIs: Quando utilizar",
                Url: "https://blog.balta.io/minimal-apis-quando-utilizar/",
                Content: "Discover the best scenarios to implement Minimal APIs",
                DateTime.Now.AddDays(-4)
            ),
            new Article(
                Title: "C# 12: Novidades do Collection Expressions",
                Url: "https://blog.balta.io/csharp-12-collection-expressions/",
                Content: "The new way to initialize collections in C#12",
                DateTime.Now.AddDays(-5)
            )
        ];
    }
}