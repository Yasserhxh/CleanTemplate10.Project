using CleanTemplate10.Project.Infrastructure.Data;
using CleanTemplate10.Project.Web.Contributors;

namespace CleanTemplate10.Project.FunctionalTests.ApiEndpoints;

[Collection("Sequential")]
public class ContributorList(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
  private readonly HttpClient _client = factory.CreateClient();

  [Fact]
  public async Task ReturnsTwoContributors()
  {
    var result = await _client.GetAndDeserializeAsync<ContributorListResponse>("/Contributors");

    Assert.Equal(SeedData.NUMBER_OF_CONTRIBUTORS, result.TotalCount);
    Assert.Contains(result.Items, i => i.Name == SeedData.Contributor1.Name);
    Assert.Contains(result.Items, i => i.Name == SeedData.Contributor2.Name);
  }
}
