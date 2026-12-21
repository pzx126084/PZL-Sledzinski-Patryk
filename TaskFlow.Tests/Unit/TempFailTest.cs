using Xunit;

namespace TaskFlow.Tests.Unit;

public class TempFailTest
{
    [Fact]
    public void ShouldFailPipeline()
    {
        Assert.True(false);
    }
}
