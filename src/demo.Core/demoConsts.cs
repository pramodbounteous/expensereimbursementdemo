using demo.Debugging;

namespace demo;

public class demoConsts
{
    public const string LocalizationSourceName = "demo";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "d2e30b29353840f0861c42d16a679ecf";
}
