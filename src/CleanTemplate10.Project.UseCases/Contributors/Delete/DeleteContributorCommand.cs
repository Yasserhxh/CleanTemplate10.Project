using CleanTemplate10.Project.Core.ContributorAggregate;

namespace CleanTemplate10.Project.UseCases.Contributors.Delete;

public record DeleteContributorCommand(ContributorId ContributorId) : ICommand<Result>;
