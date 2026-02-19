using CleanTemplate10.Project.Core.ContributorAggregate;

namespace CleanTemplate10.Project.UseCases.Contributors;
public record ContributorDto(ContributorId Id, ContributorName Name, PhoneNumber PhoneNumber);
