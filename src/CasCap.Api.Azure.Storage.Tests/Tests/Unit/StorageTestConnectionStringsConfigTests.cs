namespace CasCap.Tests.Unit;

/// <summary>Verifies configuration overlays cannot redirect destructive storage tests to an account.</summary>
[Trait("Category", "Test Configuration")]
public sealed class StorageTestConnectionStringsConfigTests
{
    [Theory]
    [InlineData("UseDevelopmentStorage=true")]
    [InlineData("usedevelopmentstorage=TRUE")]
    [InlineData(" UseDevelopmentStorage=true; ")]
    public void GetEmulatorConnectionString(string value)
    {
        var config = new StorageTestConnectionStringsConfig { Storage = value };

        Assert.Equal("UseDevelopmentStorage=true", config.GetEmulatorConnectionString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("UseDevelopmentStorage=false")]
    [InlineData("DefaultEndpointsProtocol=https;AccountName=example;AccountKey=synthetic-secret")]
    [InlineData("UseDevelopmentStorage=true;DevelopmentStorageProxyUri=https://example.com")]
    [InlineData("UseDevelopmentStorage=true;BlobEndpoint=https://example.com")]
    [InlineData("UseDevelopmentStorage=true;UseDevelopmentStorage=false")]
    public void GetEmulatorConnectionString_RejectsAccountOverrides(string? value)
    {
        var config = new StorageTestConnectionStringsConfig { Storage = value };

        var error = Assert.Throws<InvalidOperationException>(config.GetEmulatorConnectionString);

        Assert.DoesNotContain("synthetic-secret", error.ToString());
        Assert.DoesNotContain("example.com", error.ToString());
    }
}
