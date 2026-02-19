using CleanTemplate10.Project.Core.ContributorAggregate;

namespace CleanTemplate10.Project.UseCases.Contributors.Update;

public record UpdateContributorCommand(ContributorId ContributorId, ContributorName NewName) : ICommand<Result<ContributorDto>>;
