using CleanTemplate10.Project.Core.ContributorAggregate;
using Vogen;

namespace CleanTemplate10.Project.Infrastructure.Data.Config;

[EfCoreConverter<ContributorId>]
[EfCoreConverter<ContributorName>]
internal partial class VogenEfCoreConverters;
