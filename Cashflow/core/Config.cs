using DotNetEnv;

namespace Cashflow.Core.Config;

public sealed class Config
{
    public string ConnectionString { get; }

    public Config()
    {
        Env.Load("../.env");

        ConnectionString =
            Environment.GetEnvironmentVariable("DOTNET_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "DOTNET_CONNECTION_STRING not found");
    }
}