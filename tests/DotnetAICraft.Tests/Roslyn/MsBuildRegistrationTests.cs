using Microsoft.Build.Locator;
using Xunit;

namespace DotnetAICraft.Tests.Roslyn;

public class MsBuildRegistrationTests
{
    [Fact]
    public void QueryVisualStudioInstances_DoesNotReturnSdkNewerThanRuntime()
    {
        var instances = MSBuildLocator.QueryVisualStudioInstances().ToList();

        Assert.NotEmpty(instances);
        Assert.All(instances, i => Assert.True(i.Version.Major <= Environment.Version.Major,
            $"SDK {i.Version} is newer than runtime {Environment.Version}"));
    }

    [Fact]
    public void LatestInstance_IsHighestVersionAndMatchesRuntime()
    {
        var instances = MSBuildLocator.QueryVisualStudioInstances().ToList();
        var latest = instances.OrderByDescending(i => i.Version).First();

        Assert.True(latest.Version.Major <= Environment.Version.Major);
        Assert.All(instances, i => Assert.True(i.Version <= latest.Version));
    }
}
