namespace CasCap.Tests;

/// <summary>Restricts storage integration tests to the local development emulator.</summary>
internal sealed class StorageTestConnectionStringsConfig : CasCap.Common.Abstractions.IAppConfig
{
    /// <inheritdoc/>
    public static string ConfigurationSectionName => "ConnectionStrings";

    /// <summary>Gets the emulator connection string.</summary>
    public string? Storage { get; init; }

    /// <summary>Rejects account and endpoint overrides before a storage client can perform network I/O.</summary>
    public string GetEmulatorConnectionString()
    {
        const string emulator = "UseDevelopmentStorage=true";
        if (!string.Equals(Storage?.Trim().TrimEnd(';').Trim(), emulator, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Storage integration tests require ConnectionStrings:storage=UseDevelopmentStorage=true.");

        return emulator;
    }
}
