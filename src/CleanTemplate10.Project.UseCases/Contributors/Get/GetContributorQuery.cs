using CleanTemplate10.Project.Core.ContributorAggregate;

namespace CleanTemplate10.Project.UseCases.Contributors.Get;

public record GetContributorQuery(ContributorId ContributorId) : IQuery<Result<ContributorDto>>;
